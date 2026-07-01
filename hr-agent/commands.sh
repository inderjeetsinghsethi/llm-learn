#!/bin/bash

# ==============================================================================
# HR AGENT SETUP & RUN COMMANDS
# ==============================================================================
# This file serves as a reference of the commands to set up the hr-agent project,
# and can also be run directly to execute them.
#
# To make this file executable:
#   chmod +x commands.sh
#
# To run this file:
#   ./commands.sh
# ==============================================================================

# Ensure we are in the script's directory
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" &> /dev/null && pwd )"
cd "$SCRIPT_DIR"

# 1. Create a Python Virtual Environment inside fast-api/ if it doesn't exist
if [ ! -d "fast-api/.venv" ]; then
    echo "Creating virtual environment inside fast-api/.venv..."
    python3 -m venv fast-api/.venv
else
    echo "Virtual environment fast-api/.venv already exists."
fi

# 2. Activate the Virtual Environment
echo "Activating virtual environment..."
source fast-api/.venv/bin/activate

# 3. Upgrade pip and install dependencies
echo "Installing dependencies from fast-api/requirements.txt..."
pip install --upgrade pip
pip install -r fast-api/requirements.txt

# 4. Prompt to run the backend or frontend
echo "=================================================="
echo "HR Agent Setup Complete."
echo "Select an option:"
echo "1) Run FastAPI Backend (app.py)"
echo "2) Run React Frontend (npm run dev)"
echo "3) Exit (keep virtual environment active)"
echo "=================================================="
read -p "Enter choice [1-3]: " choice

case $choice in
    1)
        echo "Starting FastAPI Backend..."
        cd fast-api && python app.py
        ;;
    2)
        echo "Starting React Frontend..."
        cd frontend
        if [ ! -d "node_modules" ]; then
            echo "node_modules not found, running npm install..."
            npm install
        fi
        npm run dev
        ;;
    *)
        echo "Setup complete. Virtual environment remains active."
        ;;
esac
