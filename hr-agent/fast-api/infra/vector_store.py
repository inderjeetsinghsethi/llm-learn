import os
import re
from pathlib import Path

from dotenv import load_dotenv
from pypdf import PdfReader

from langchain_core.documents import Document
from langchain_google_genai import GoogleGenerativeAIEmbeddings
from langchain_chroma import Chroma


# --------------------------------------------------
# 1. Environment Setup
# --------------------------------------------------

PROJECT_ROOT = Path(__file__).resolve().parent.parent

dotenv_path = PROJECT_ROOT.parent / "rag-basic" / ".env"
load_dotenv(dotenv_path)

# fallback
if not os.getenv("GOOGLE_API_KEY"):
    load_dotenv(PROJECT_ROOT / ".env")

if not os.getenv("GOOGLE_API_KEY"):
    load_dotenv(PROJECT_ROOT.parent / ".env")

if not os.getenv("GOOGLE_API_KEY"):
    raise ValueError("GOOGLE_API_KEY not found in environment.")


# --------------------------------------------------
# 2. Paths
# --------------------------------------------------

KNOWLEDGE_BASE_DIR = PROJECT_ROOT / "knowledge-base"
VECTOR_DB_DIR = PROJECT_ROOT / "vector_db"


# --------------------------------------------------
# 3. Load Documents
# --------------------------------------------------

def load_document(file_path: str) -> str:
    """
    Loads text content from a PDF.
    """
    ext = os.path.splitext(file_path)[1].lower()
    
    if ext == ".pdf":
        reader = PdfReader(file_path)
        full_text = ""
        for page in reader.pages:
            page_text = page.extract_text() or ""
            full_text += page_text + "\n\n"
        return full_text
    else:
        raise ValueError(f"Unsupported file format: {ext}")


def load_documents():
    """
    Loads all PDF files from the knowledge-base directory.
    """
    documents = []
    pdf_files = list(KNOWLEDGE_BASE_DIR.glob("*.pdf"))

    if not pdf_files:
        print(f"No PDFs found in {KNOWLEDGE_BASE_DIR}")
        return []

    for pdf_file in pdf_files:
        print(f"Reading {pdf_file.name}...")
        try:
            full_text = load_document(str(pdf_file))
            documents.append({
                "file_name": pdf_file.name,
                "content": full_text
            })
        except Exception as e:
            print(f"Error loading {pdf_file.name}: {e}")

    return documents


# --------------------------------------------------
# 4. Semantic Chunking
# --------------------------------------------------

def chunk_documents(documents):
    chunks = []

    for doc in documents:
        # Split chunks by business workflow if present
        if "BUSINESS WORKFLOW:" in doc["content"]:
            split_chunks = doc["content"].split("BUSINESS WORKFLOW:")[1:]
            for index, chunk in enumerate(split_chunks):
                chunk = chunk.strip()
                if not chunk:
                    continue
                chunks.append({
                    "chunk_id": index,
                    "file_name": doc["file_name"],
                    "content": f"BUSINESS WORKFLOW: {chunk}"
                })
        else:
            # Fallback simple chunking if "BUSINESS WORKFLOW:" is not present
            text = doc["content"].strip()
            if text:
                chunks.append({
                    "chunk_id": 0,
                    "file_name": doc["file_name"],
                    "content": text
                })

    return chunks


# --------------------------------------------------
# 5. Build Vector Store
# --------------------------------------------------

def build_vector_store(chunks, file_name):
    """
    Incremental vector update.
    If file already exists:
    - remove old chunks
    - insert fresh chunks

    If new file:
    - just append chunks
    """
    print(f"Updating vector store for: {file_name}")

    embeddings = GoogleGenerativeAIEmbeddings(
        model="models/gemini-embedding-001"
    )

    # Load existing vector store (or create if not exists)
    vector_store = Chroma(
        persist_directory=str(VECTOR_DB_DIR),
        embedding_function=embeddings
    )

    # Check if vectors for this file already exist
    existing_docs = vector_store.get(
        where={"source": file_name}
    )

    # Delete old vectors (important for updates)
    if existing_docs and existing_docs.get("ids"):
        print(f"Deleting old vectors for {file_name}")
        vector_store.delete(ids=existing_docs["ids"])

    docs = []
    for chunk in chunks:
        domain = "hr" if "hr" in chunk["file_name"].lower() else "ecommerce"
        docs.append(
            Document(
                page_content=chunk["content"],
                metadata={
                    "source": chunk["file_name"],
                    "chunk_id": chunk["chunk_id"],
                    "domain": domain
                }
            )
        )

    # Add new chunks incrementally
    if docs:
        vector_store.add_documents(docs)

    print(f"Vector store updated successfully for {file_name}")
    return vector_store


# --------------------------------------------------
# 6. Delete from Vector Store
# --------------------------------------------------

def delete_document_from_vector_store(file_name):
    """
    Deletes all chunks of a specific document from vector DB.
    Used when document is deleted from UI.
    """
    print(f"Deleting vectors for: {file_name}")

    embeddings = GoogleGenerativeAIEmbeddings(
        model="models/gemini-embedding-001"
    )

    vector_store = Chroma(
        persist_directory=str(VECTOR_DB_DIR),
        embedding_function=embeddings
    )

    existing_docs = vector_store.get(
        where={"source": file_name}
    )

    if existing_docs and existing_docs.get("ids"):
        vector_store.delete(ids=existing_docs["ids"])
        print(f"Deleted vectors for {file_name}")
    else:
        print(f"No vectors found for {file_name}")


# --------------------------------------------------
# 7. Load or Build Vector Store
# --------------------------------------------------

def get_or_build_vector_store():
    """
    Loads existing vector database or builds it if missing.
    """
    embeddings = GoogleGenerativeAIEmbeddings(
        model="models/gemini-embedding-001"
    )

    if not VECTOR_DB_DIR.exists() or not any(VECTOR_DB_DIR.iterdir()):
        print("Vector database not found. Building...")

        raw_docs = load_documents()

        if not raw_docs:
            print("No source documents found.")
            return None

        chunks = chunk_documents(raw_docs)
        print(f"Created {len(chunks)} semantic chunks")

        for doc in raw_docs:
            doc_chunks = chunk_documents([doc])
            build_vector_store(
                chunks=doc_chunks,
                file_name=doc["file_name"]
            )

    print("Found existing vector database. Loading...")

    return Chroma(
        persist_directory=str(VECTOR_DB_DIR),
        embedding_function=embeddings
    )
