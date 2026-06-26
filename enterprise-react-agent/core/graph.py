from langgraph.graph import StateGraph, START, END
from langgraph.prebuilt import ToolNode
from langgraph.checkpoint.memory import MemorySaver

from langchain_google_genai import ChatGoogleGenerativeAI
from langchain_core.messages import SystemMessage

from core.state import AgentState
from core.tools import TOOLS
from core.prompts import SYSTEM_PROMPT


# --------------------------------------------------
# LLM Setup
# --------------------------------------------------

llm = ChatGoogleGenerativeAI(
    model="gemini-2.0-flash"
)

llm_with_tools = llm.bind_tools(TOOLS)


# --------------------------------------------------
# Chatbot Node
# --------------------------------------------------

def chatbot(state: AgentState):
    """
    Main reasoning node.
    Uses conversation history + tools.
    """

    messages = state["messages"]

    response = llm_with_tools.invoke(
        [SystemMessage(content=SYSTEM_PROMPT)] + messages
    )

    return {
        "messages": [response]
    }


# --------------------------------------------------
# Conditional Router
# --------------------------------------------------

def should_continue(state: AgentState):
    """
    If LLM requested tool call → go to tools.
    Else → finish.
    """

    last_message = state["messages"][-1]

    if hasattr(last_message, "tool_calls") and last_message.tool_calls:
        return "tools"

    return END


# --------------------------------------------------
# Build Graph
# --------------------------------------------------

tool_node = ToolNode(TOOLS)

graph_builder = StateGraph(AgentState)

graph_builder.add_node("chatbot", chatbot)
graph_builder.add_node("tools", tool_node)

graph_builder.add_edge(START, "chatbot")

graph_builder.add_conditional_edges(
    "chatbot",
    should_continue
)

graph_builder.add_edge(
    "tools",
    "chatbot"
)


# --------------------------------------------------
# Memory
# --------------------------------------------------

memory = MemorySaver()


# --------------------------------------------------
# Compile
# --------------------------------------------------

graph = graph_builder.compile(
    checkpointer=memory
)