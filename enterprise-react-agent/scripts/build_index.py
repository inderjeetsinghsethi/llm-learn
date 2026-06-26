import sys
import shutil
from pathlib import Path

# Add the root directory to python path to import infra.vector_store
sys.path.append(str(Path(__file__).resolve().parent.parent))

from infra.vector_store import load_documents, chunk_documents, build_vector_store, VECTOR_DB_DIR

def main():
    # Delete existing vector database directory if it exists
    if VECTOR_DB_DIR.exists():
        print(f"Deleting existing vector database at '{VECTOR_DB_DIR}'...")
        shutil.rmtree(VECTOR_DB_DIR)

    print("Loading documents...")
    docs = load_documents()
    if not docs:
        print("No documents found to index.")
        return
        
    print(f"Loaded {len(docs)} documents.")
    
    print("Chunking documents...")
    chunks = chunk_documents(docs)
    print(f"Created {len(chunks)} chunks.")
    
    print("Building vector database...")
    build_vector_store(chunks)

if __name__ == "__main__":
    main()
