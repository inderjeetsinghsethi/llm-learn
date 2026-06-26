import os
from pathlib import Path
from dotenv import load_dotenv
from pypdf import PdfReader
from langchain_core.documents import Document
from langchain_text_splitters import RecursiveCharacterTextSplitter
from langchain_google_genai import GoogleGenerativeAIEmbeddings, ChatGoogleGenerativeAI
from langchain_chroma import Chroma

# 1. Load environment variables from .env file
load_dotenv()

# Ensure Gemini API key is configured
if not os.getenv("GOOGLE_API_KEY"):
    raise ValueError("GOOGLE_API_KEY is missing. Please set it in your .env file.")

# Define paths
KNOWLEDGE_BASE_DIR = Path("knowledge_base/raw")
VECTOR_DB_DIR = Path("vector_db")

# 2. Document Ingestion Functions
def load_documents():
    """Loads PDF documents from the knowledge_base/raw folder."""
    documents = []
    pdf_files = list(KNOWLEDGE_BASE_DIR.glob("*.pdf"))
    
    if not pdf_files:
        print(f"No PDFs found in {KNOWLEDGE_BASE_DIR}. Please place your PDFs there.")
        return []

    for pdf_file in pdf_files:
        print(f"Reading {pdf_file.name}...")
        reader = PdfReader(pdf_file)
        full_text = ""
        for page in reader.pages:
            full_text += (page.extract_text() or "") + "\n"
        
        documents.append({
            "file_name": pdf_file.name,
            "content": full_text
        })
    return documents

def chunk_documents(documents):
    """Splits loaded document texts into smaller, overlapping chunks."""
    splitter = RecursiveCharacterTextSplitter(
        chunk_size=800,
        chunk_overlap=150
    )
    chunks = []
    for doc in documents:
        split_chunks = splitter.split_text(doc["content"])
        for chunk in split_chunks:
            chunks.append({
                "file_name": doc["file_name"],
                "content": chunk
            })
    return chunks

def build_vector_store(chunks):
    """Creates embeddings for the text chunks and saves them into the vector database."""
    print("Generating embeddings and building Chroma vector database...")
    embeddings = GoogleGenerativeAIEmbeddings(model="models/gemini-embedding-001")
    
    docs = [
        Document(page_content=chunk["content"], metadata={"source": chunk["file_name"]})
        for chunk in chunks
    ]
    
    vector_store = Chroma.from_documents(
        documents=docs,
        embedding=embeddings,
        persist_directory=str(VECTOR_DB_DIR)
    )
    print("Vector database built and saved successfully!")
    return vector_store

def get_or_build_vector_store():
    """Loads existing Chroma vector database or builds a new one if it doesn't exist."""
    embeddings = GoogleGenerativeAIEmbeddings(model="models/gemini-embedding-001")
    
    # If the database directory doesn't exist or is empty, build it
    if not VECTOR_DB_DIR.exists() or not any(VECTOR_DB_DIR.iterdir()):
        print("Vector database not found. Let's build it first...")
        raw_docs = load_documents()
        if not raw_docs:
            print("Cannot build vector database: no source documents found.")
            return None
        chunks = chunk_documents(raw_docs)
        return build_vector_store(chunks)
    else:
        print("Found existing vector database. Loading it...")
        return Chroma(
            persist_directory=str(VECTOR_DB_DIR),
            embedding_function=embeddings
        )

# 3. System Prompt Configuration
SYSTEM_PROMPT = """
You are an assistant specialized in the research paper "Attention Is All You Need" (the Transformer paper).

Answer questions about the paper using only the provided document context and previous conversation context.

Rules:
- Use the retrieved document context and chat history.
- Do not guess or make up information.
- If the answer is not found, say:
  "I could not find this in the provided document context."
- Keep answers simple, technical, and clear.
- Understand follow-up questions based on previous conversation.
- If the question refers to earlier discussion, use the conversation context to understand it.
- If the question is outside the scope of the paper, politely say you can only help with questions related to the "Attention Is All You Need" paper.
"""

# 4. Interactive Chat Loop
def main():
    print("==================================================")
    # Load/Initialize the Vector Store
    vector_store = get_or_build_vector_store()
    if not vector_store:
        return

    # Initialize Gemini model
    llm = ChatGoogleGenerativeAI(model="gemini-2.5-flash")
    chat_history = []

    print("\nChatbot is ready! Ask anything about the paper. Type 'exit' to quit.\n")

    while True:
        try:
            user_question = input("You: ").strip()
            if not user_question:
                continue

            if user_question.lower() == "exit":
                print("Goodbye!")
                break

            # Retrieve top 3 relevant sections from vector database
            results = vector_store.similarity_search(user_question, k=3)
            context = "\n\n".join([res.page_content for res in results])

            # Construct the final prompt
            final_prompt = f"""
{SYSTEM_PROMPT}

Chat History:
{chat_history}

Document Context:
{context}

Question:
{user_question}
"""

            # Print compiled prompt for transparency/learning
            print("\n==================== PROMPT SENT TO LLM ====================")
            print(final_prompt.strip())
            print("============================================================\n")

            # Invoke model and print response
            response = llm.invoke(final_prompt)
            print(f"Assistant: {response.content}\n")

            # Update chat history
            chat_history.append(f"User: {user_question}")
            chat_history.append(f"Assistant: {response.content}")

        except KeyboardInterrupt:
            print("\nGoodbye!")
            break
        except Exception as e:
            print(f"\nError: {e}\n")

if __name__ == "__main__":
    main()
