import os
import shutil
from datetime import datetime
from typing import List

from fastapi import FastAPI, UploadFile, File, Depends, HTTPException, status
from fastapi.middleware.cors import CORSMiddleware
from sqlalchemy.orm import Session
import uvicorn

from database import SessionLocal, engine, Base
from models import Document
from infra.vector_store import (
    build_vector_store,
    load_document,
    chunk_documents,
    delete_document_from_vector_store
)

# Upload directory
UPLOAD_DIR = "uploads"
os.makedirs(UPLOAD_DIR, exist_ok=True)

# Create database + tables
Base.metadata.create_all(bind=engine)

app = FastAPI(
    title="HR Document Agent API",
    description="Upload, list, version and delete HR documents",
    version="1.0.0"
)

# CORS configuration to communicate with the React frontend
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Database dependency
def get_db():
    db = SessionLocal()
    try:
        yield db
    finally:
        db.close()

@app.get("/")
def read_root():
    return {"message": "HR Document Agent API is active!"}

@app.get("/documents")
def list_documents(db: Session = Depends(get_db)):
    """
    Retrieve all uploaded documents from SQLite.
    """
    documents = db.query(Document).all()
    return documents

@app.post("/upload-documents", status_code=status.HTTP_201_CREATED)
async def upload_documents(
    files: List[UploadFile] = File(...),
    db: Session = Depends(get_db)
):
    """
    Upload documents, save them physically,
    store metadata in SQLite, and index in Chroma vector DB.
    """
    results = []
    allowed_extensions = {".pdf", ".docx", ".txt"}

    for file in files:
        file_name = file.filename or "unnamed_file"
        content_type = file.content_type or "application/octet-stream"
        ext = os.path.splitext(file_name)[1].lower()
        # Validate file type
        if ext not in allowed_extensions:
            results.append({
                "file_name": file_name,
                "status": "failed",
                "message": "Unsupported file type. Only PDF, DOCX, and TXT are allowed."
            })
            continue
        file_path = os.path.join(UPLOAD_DIR, file_name)
        # Save file to disk
        with open(file_path, "wb") as buffer:
            shutil.copyfileobj(file.file, buffer)
        
        # Check if file already exists in DB
        existing_doc = db.query(Document).filter(
            Document.file_name == file_name
        ).first()
        
        if existing_doc:
            # Increment version
            existing_doc.version += 1
            existing_doc.status = "Updated"
            existing_doc.uploaded_at = datetime.utcnow()
            existing_doc.file_path = file_path
            existing_doc.file_type = content_type
            db.commit()
            results.append({
                "file_name": file_name,
                "status": "updated",
                "message": "Document updated successfully",
                "version": existing_doc.version,
                "id": existing_doc.id
            })
        else:
            # Create new record
            new_doc = Document(
                file_name=file_name,
                file_path=file_path,
                file_type=content_type,
                version=1,
                status="Uploaded"
            )
            db.add(new_doc)
            db.commit()
            db.refresh(new_doc)
            results.append({
                "file_name": file_name,
                "status": "uploaded",
                "message": "Document uploaded successfully",
                "version": new_doc.version,
                "id": new_doc.id
            })

        # Incrementally build/update the vector store for this specific file
        try:
            raw_text = load_document(file_path)
            raw_doc = [{
                "file_name": file_name,
                "content": raw_text
            }]
            chunks = chunk_documents(raw_doc)
            build_vector_store(
                chunks=chunks,
                file_name=file_name
            )
        except Exception as e:
            print(f"Error indexing document {file_name} in vector store: {e}")
            # Note: we do not raise HTTP error here so that the SQL save still succeeds,
            # but we print/log it.

    return {"results": results}

@app.delete("/documents/{doc_id}")
def delete_document(doc_id: int, db: Session = Depends(get_db)):
    """
    Delete document from SQLite, disk, and Chroma vector DB.
    """
    document = db.query(Document).filter(
        Document.id == doc_id
    ).first()

    if not document:
        raise HTTPException(
            status_code=status.HTTP_404_NOT_FOUND,
            detail=f"Document with ID {doc_id} not found."
        )

    # Delete physical file
    if os.path.exists(document.file_path):
        try:
            os.remove(document.file_path)
        except Exception as e:
            print(f"Error removing physical file {document.file_path}: {e}")

    # Delete from vector store
    try:
        delete_document_from_vector_store(document.file_name)
    except Exception as e:
        print(f"Error removing vectors for {document.file_name}: {e}")


    # Delete DB record
    db.delete(document)
    db.commit()
    return {"message": f"Document {doc_id} deleted successfully."}

if __name__ == "__main__":
    uvicorn.run("app:app", host="0.0.0.0", port=8000, reload=True)
