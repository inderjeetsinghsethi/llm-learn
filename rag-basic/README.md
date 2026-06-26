# LangChain RAG Chatbot

A simple, beginner-friendly Retrieval-Augmented Generation (RAG) chatbot built with LangChain, Chroma vector database, and Google Gemini.

It reads the "Attention Is All You Need" paper from the `knowledge_base/raw/` directory and answers questions about it, using conversation history and retrieved sections from the paper.

## Project Structure
- `main.py`: The entire RAG pipeline in one single, fully-commented file (loading PDFs, splitting text, generating embeddings, saving/loading the vector database, and runnning the chatbot CLI loop).
- `requirements.txt`: Python package dependencies.
- `.env`: Environment variables (contains your `GOOGLE_API_KEY`).
- `knowledge_base/raw/`: Folder containing the source PDF documents to index.
- `vector_db/`: Directory where Chroma stores the generated embeddings index (automatically created).

## Setup Instructions

1. **Clone & Navigate** to the RAG project directory:
   ```bash
   cd langchain-learning/rag-basic
   ```

2. **Create a Virtual Environment**:
   ```bash
   python3 -m venv .venv
   source .venv/bin/activate
   ```

3. **Install Dependencies**:
   ```bash
   pip install -r requirements.txt
   ```

4. **Configure Environment Variables**:
   Create a `.env` file in the root of the project with your Gemini API key:
   ```env
   GOOGLE_API_KEY=your-actual-api-key-here
   ```

## Running the Chatbot

Start the chatbot using:
```bash
python main.py
```

The script will automatically detect if `vector_db/` exists. If not, it will read the PDF, build the vector database, and launch the interactive chat. It also prints the full compiled prompt sent to Gemini on every query so you can inspect the RAG workflow.
