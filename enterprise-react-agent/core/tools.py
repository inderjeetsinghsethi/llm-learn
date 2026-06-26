import os
import requests
from pathlib import Path
from dotenv import load_dotenv

from langchain.tools import tool
from infra.vector_store import get_or_build_vector_store

# Load environment variables
PROJECT_ROOT = Path(__file__).resolve().parent.parent
load_dotenv(PROJECT_ROOT / ".env")


# --------------------------------------------------
# Load vector store once
# --------------------------------------------------

vector_store = get_or_build_vector_store()


# --------------------------------------------------
# Tool 1: Semantic API Catalog Search
# --------------------------------------------------

@tool
def search_api_catalog(query: str) -> str:
    """
    Search the API knowledge base to discover business capabilities,
    API endpoints, entity relationships, and use cases.

    Use this tool first when:
    - you do not know which API endpoint to call
    - you need business context
    - you need relationship understanding
    - you need aggregation capabilities
    """
    retriever = vector_store.as_retriever(
        search_kwargs={"k": 4}
    )

    docs = retriever.invoke(query)

    if not docs:
        return "No relevant API capability found."

    return "\n\n".join(
        [doc.page_content for doc in docs]
    )


# --------------------------------------------------
# Tool 2: HR API Executor
# --------------------------------------------------

@tool
def hr_api(endpoint: str) -> str:
    """
    Executes an HR API endpoint.

    Input:
    - endpoint: relative HR API endpoint

    Returns:
    - API response
    """
    base_url = os.getenv("DATA_API_ENDPOINT", "http://localhost:5000")

    url = f"{base_url}{endpoint}"

    try:
        response = requests.get(url)
        response.raise_for_status()
        return response.text

    except Exception as e:
        return f"HR API Error: {str(e)}"


# --------------------------------------------------
# Tool 3: Ecommerce API Executor
# --------------------------------------------------

@tool
def ecommerce_api(endpoint: str) -> str:
    """
    Executes an Ecommerce API endpoint.

    Input:
    - endpoint: relative Ecommerce API endpoint

    Returns:
    - API response
    """
    base_url = os.getenv("DATA_API_ENDPOINT", "http://localhost:5000")

    url = f"{base_url}{endpoint}"

    try:
        response = requests.get(url)
        response.raise_for_status()
        return response.text

    except Exception as e:
        return f"Ecommerce API Error: {str(e)}"


# --------------------------------------------------
# Tool Registry
# --------------------------------------------------

TOOLS = [
    search_api_catalog,
    hr_api,
    ecommerce_api
]