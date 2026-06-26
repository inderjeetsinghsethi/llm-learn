#!/bin/bash

# ==============================================================================
# SETUP & RUN COMMANDS REFERENCE
# ==============================================================================
# This file serves as a reference of the commands to set up the project,
# and can also be run directly to execute them all sequentially.
#
# To make this file executable:
#   chmod +x commands.sh
#
# To run this file:
#   ./commands.sh
# ==============================================================================

# 1. Create a Python Virtual Environment
# Command: python3 -m venv .venv
if [ ! -d ".venv" ]; then
    echo "Creating virtual environment (.venv)..."
    python3 -m venv .venv
else
    echo "Virtual environment (.venv) already exists."
fi

# 2. Activate the Virtual Environment
# Command: source .venv/bin/activate
echo "Activating virtual environment..."
source .venv/bin/activate

# 3. Upgrade pip and install dependencies
# Command: pip install --upgrade pip && pip install -r rag-basic/requirements.txt
echo "Installing dependencies from rag-basic/requirements.txt..."
pip install --upgrade pip
pip install -r rag-basic/requirements.txt

# 4. Copy environment variables file if it doesn't exist
if [ ! -f "rag-basic/.env" ] && [ -f "rag-basic/.env.example" ]; then
    echo "Creating rag-basic/.env from example template..."
    cp rag-basic/.env.example rag-basic/.env
    echo "IMPORTANT: Please open rag-basic/.env and set your GOOGLE_API_KEY."
fi

# 5. Select and Run an Application
echo "=================================================="
echo "Select a script to run:"
echo "1) RAG Chatbot (rag-basic/main.py)"
echo "2) E-commerce Data Generator (enterprise-react-agent/data/ecommerce_data.py)"
echo "3) Enterprise Data Generator (enterprise-react-agent/data/enterprise_data.py)"
echo "4) C# data-api (Simple JSON reader)"
echo "5) C# EnterpriseAgentApi (Rich Domain API)"
echo "6) Exit (keep virtual environment active)"
echo "=================================================="
read -p "Enter choice [1-6]: " choice

case $choice in
    1)
        echo "Running the RAG chatbot..."
        (cd rag-basic && python main.py)
        ;;
    2)
        echo "Running E-commerce Data Generator..."
        python enterprise-react-agent/data/ecommerce_data.py
        ;;
    3)
        echo "Running Enterprise Data Generator..."
        python enterprise-react-agent/data/enterprise_data.py
        ;;
    4)
        echo "Running C# data-api..."
        dotnet run --project backend/data-api/data-api.csproj
        ;;
    5)
        echo "Running C# EnterpriseAgentApi..."
        dotnet run --project backend/EnterpriseAgentApi/EnterpriseAgentApi.csproj
        ;;
    *)
        echo "Environment setup complete. Virtual environment remains active."
        ;;
esac
