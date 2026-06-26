# LangChain Learning Workspace

Welcome to your LangChain learning workspace! This workspace contains multiple sub-projects designed to help you learn LangChain and build interactive AI applications.

## Projects
1. **[RAG Chatbot](file:///Users/inderjeetsinghsethi/work/git/langchain-learning/rag-basic/)**: A Retrieval-Augmented Generation chatbot built with LangChain, Chroma vector database, and Google Gemini.
2. **[Enterprise ReAct Agent Project](file:///Users/inderjeetsinghsethi/work/git/langchain-learning/enterprise-react-agent/)**: A project workspace for building agentic workflows with LangGraph.

---

## Quick Start Commands

You can set up and run the applications using the commands below from the project root.

### 1. Create a Python Virtual Environment
```bash
python3 -m venv .venv
```

### 2. Activate the Virtual Environment
```bash
source .venv/bin/activate
```

### 3. Install Dependencies (e.g., for RAG Chatbot)
```bash
pip install --upgrade pip
pip install -r rag-basic/requirements.txt
```

### 4. Run the Applications

- **RAG Chatbot:**
  ```bash
  python rag-basic/main.py
  ```

- **E-commerce Data Generator:**
  ```bash
  python enterprise-react-agent/data/ecommerce_data.py
  ```

- **Enterprise Data Generator:**
  ```bash
  python enterprise-react-agent/data/enterprise_data.py
  ```

- **C# Data API (Swagger + Endpoints):**
  ```bash
  dotnet run --project backend/data-api/data-api.csproj
  ```

---

## Automated Execution Script

A helper script [commands.sh](file:///Users/inderjeetsinghsethi/work/git/langchain-learning/commands.sh) has been created at the root directory to automate these steps.

To run the setup and choose which script to execute:
```bash
./commands.sh
```


---

## Contributing Policy

- **Branching:** To make any changes, please create your own branch first, apply your changes, and submit a Pull Request.
- **Main Branch Protection:** The `main` branch is protected. Direct commits to `main` are restricted and can only be merged by the owner.
- **Branch Protection Test:** Staged (testing direct push authorization).
