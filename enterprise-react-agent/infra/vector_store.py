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

        reader = PdfReader(pdf_file)
        full_text = ""

        for page in reader.pages:
            page_text = page.extract_text() or ""
            full_text += page_text + "\n\n"

        documents.append({
            "file_name": pdf_file.name,
            "content": full_text
        })

    return documents


# --------------------------------------------------
# 4. Semantic Chunking
# --------------------------------------------------

def chunk_documents(documents):
    chunks = []

    for doc in documents:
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

    return chunks


# --------------------------------------------------
# 5. Build Vector Store
# --------------------------------------------------

def build_vector_store(chunks):
    """
    Creates embeddings and persists Chroma vector database.
    """
    print("Generating embeddings and building vector database...")

    embeddings = GoogleGenerativeAIEmbeddings(
        model="models/gemini-embedding-001"
    )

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

    vector_store = Chroma.from_documents(
        documents=docs,
        embedding=embeddings,
        persist_directory=str(VECTOR_DB_DIR)
    )

    print("Vector database built successfully!")

    return vector_store


# --------------------------------------------------
# 6. Load or Build Vector Store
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

        return build_vector_store(chunks)

    print("Found existing vector database. Loading...")

    return Chroma(
        persist_directory=str(VECTOR_DB_DIR),
        embedding_function=embeddings
    )
