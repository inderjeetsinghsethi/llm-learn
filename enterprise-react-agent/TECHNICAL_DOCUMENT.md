# Technical Document: Enterprise ReAct Agent Project

This document provides a comprehensive overview of the architecture, components, key achievements, and execution flow of the **Enterprise ReAct Agent** project. It is structured to serve as context for taking guidance on learning paths from ChatGPT or other LLM advisors.

---

## 1. Project Goal & Overview

The **Enterprise ReAct Agent** is a production-inspired AI agent system built using **LangGraph** (Python) and **ASP.NET Core Web API** (C# .NET). 

### The Problem it Solves
Large Language Models (LLMs) have context window limitations and cannot read entire enterprise databases (e.g., thousands of employees, products, or transactions) in a single prompt. Furthermore, LLMs tend to hallucinate API endpoints when asked to fetch external data.

### The Solution
This project solves these limitations by implementing a **ReAct (Reasoning + Action) agent loop**:
1. **Decoupled Data Storage**: Keeps the heavy transaction data in a high-performance C# backend.
2. **Semantic Discovery (RAG)**: Uses a local vector database (Chroma DB) to store the *definitions* and *workflows* of the available APIs.
3. **Reasoning-Driven Action**: The agent queries the API catalog to "discover" the correct REST endpoint and parameters, executes the endpoints via Python tools, and aggregates the results to answer complex user queries.

---

## 2. Architecture & Tech Stack

The system is split into three main layers:

```mermaid
graph TD
    User([User CLI]) <--> Agent[LangGraph ReAct Agent]
    Agent <--> LLM[Gemini 3.5 Flash]
    Agent <--> Chroma[Chroma Vector Store <br/> API Catalog]
    Agent <--> WebAPI[C# EnterpriseAgentApi <br/> Port 5001]
    WebAPI <--> Data[(In-Memory Mock Database <br/> 100K+ records)]
```

### A. Agent & Orchestration Layer (Python)
*   **LangGraph (`StateGraph`)**: Manages the agentic loop, system states, and message passing.
*   **LangChain & Google GenAI**: Connects to `gemini-3.5-flash` using `ChatGoogleGenerativeAI`.
*   **Memory (`MemorySaver`)**: A checkpointer that stores thread-specific conversation state, enabling multi-turn dialogues, follow-up questions, and context preservation.

### B. Vector Discovery Layer (RAG)
*   **Chroma DB**: Houses embeddings of business workflows and API documentation.
*   **Semantic Chunking**: Custom parser in [vector_store.py](file:///Users/inderjeetsinghsethi/work/git/langchain-learning/enterprise-react-agent/infra/vector_store.py) that splits PDF guides (`ecommerce_business_workflows.pdf`, `hr_business_workflows.pdf`) by the header `BUSINESS WORKFLOW:` to ensure contextually complete API documentation blocks.
*   **Embeddings**: Generated using Google's `models/gemini-embedding-001`.

### C. Enterprise Data Layer (C# .NET)
*   **ASP.NET Core 8 Web API (`EnterpriseAgentApi`)**: Exposes REST endpoints for HR, E-commerce, and cross-domain Analytics.
*   **Scale**: Serves structured records generated dynamically in-memory matching the schema of custom Python scripts:
    *   **HR Domain**: 5,000 employees, 50 departments, 100 managers, 150 projects, 30,000 leave records, 50,000 payroll lines, and 100,000 timesheets.
    *   **E-commerce Domain**: 3,000 customers, 1,000 products, 30 categories, 20,000 orders, 60,000 items, and 15,000 reviews.
*   **Analytics Controller**: Exposes composite operations (e.g., *Employee 360*, *Customer Lifetime Value (CLV)*, *Carrier Performance*, *Top Leave Departments*) that calculate aggregations on the server, avoiding heavy token transfers to the LLM.

---

## 3. Core Components

### 1. State Graph (`core/graph.py`)
Defines the ReAct execution flow with two nodes (`chatbot` and `tools`) and a conditional router (`should_continue`).
*   **`chatbot` Node**: Takes `AgentState` containing the conversation history, injects the system prompt, and calls the LLM with registered tools.
*   **`should_continue` conditional router**: Checks if the LLM's response contains tool calls. If yes, routes to `tools`; otherwise, terminates at `END`.
*   **Checkpointing**: Memory is saved using `MemorySaver` using `thread_id` configurations (e.g., `enterprise_user_2`).

### 2. Tools (`core/tools.py`)
Exposes three critical capabilities:
*   `search_api_catalog(query: str)`: Executes a similarity search on Chroma DB to fetch details on business capabilities, endpoints, and relationships.
*   `hr_api(endpoint: str)`: Sends GET requests to the C# HR endpoints.
*   `ecommerce_api(endpoint: str)`: Sends GET requests to the C# E-commerce endpoints.

### 3. System Prompts & Guardrails (`core/prompts.py`)
Sets strict operational boundaries for the LLM:
*   Enforces "Reason before Acting".
*   Prohibits endpoint guessing; mandates calling `search_api_catalog` first when uncertain.
*   Instructs how to aggregate multi-step data (e.g., matching customer records with orders and shipments).
*   Enforces resolution of history-dependent queries (e.g., "Who works in Engineering?" followed by "Who among them earns the most?").

---

## 4. Key Achievements

1.  **Context-Optimized Scale**: Successfully interfaces LLMs with datasets exceeding 150,000 records without hitting model context limits by pushing data fetching, filtering, and aggregation to the C# Web API endpoints.
2.  **No-Guess Tool Call Registry**: Rather than registering dozens of individual endpoint tools (which bloats LLM prompt size and degrades instruction-following), the agent registers a single semantic discovery tool (`search_api_catalog`) and two domain execution tools (`hr_api`/`ecommerce_api`). The LLM discovers *how* to call the API dynamically.
3.  **Cross-Domain Aggregations**: The agent can perform composite reasoning, calling the API catalog first, querying employee payroll, correlating it with timesheets, and returning exact analytical outputs.
4.  **Robust Checkpointing**: Supports stateful session recovery. A user can pause the conversation, resume under the same `thread_id`, and reference previous answers seamlessly.

---

## 5. Learning Path Guidance (To Share with ChatGPT)

When sharing this document with ChatGPT, use the following prompts to get targeted guidance on expanding your LLM and LangGraph skillset:

### Prompts for learning path discussion:

> **Prompt 1: Advanced LangGraph Orchestration Patterns**
> *"I have built a ReAct agent using LangGraph and a C# REST backend as described in this tech document. I want to expand this to handle production concerns. Can you explain how I can integrate **Human-in-the-Loop (HITL)** for sensitive tool executions (like payroll modifications) and how to handle **parallel tool execution** when the agent wants to call both `hr_api` and `ecommerce_api` simultaneously?"*

> **Prompt 2: RAG Optimization & Vector Search**
> *"Our project uses Chroma DB with a custom split on `BUSINESS WORKFLOW:` to index API descriptions. How can I implement **Hybrid Search (Sparse + Dense)** or **Metadata Filtering** in LangChain/Chroma so the agent can narrow down the search to either 'HR' or 'Ecommerce' documents based on user intent?"*

> **Prompt 3: Memory & State Summarization**
> *"Currently, we use `MemorySaver` to store all messages. As conversations grow long, this will bloat the token count. How can I implement a **Message Summary / State Reduction** pattern in LangGraph where old messages are compiled into a summary node while preserving active context?"*

> **Prompt 4: LLM Evaluation (Agent Benchmarking)**
> *"I want to set up automated evaluation for this agent to measure: 1) whether it successfully chooses the right tools, and 2) if it hallucinates API arguments. What are the best practices for agent benchmarking using tools like **LangSmith** or **Ragas** in this setup?"*
