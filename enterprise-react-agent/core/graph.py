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
    model="gemini-3.5-flash"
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

    llm_input = [SystemMessage(content=SYSTEM_PROMPT)] + messages

    # Print what we are sending to the LLM
    print("\n=== Sending to LLM ===")
    for idx, msg in enumerate(llm_input):
        print(f"Message {idx} ({type(msg).__name__}):")
        # Truncate system prompt content for cleaner terminal output
        if idx == 0 and len(msg.content) > 100:
            print(f"  Content: {repr(msg.content[:100])}... [truncated system prompt]")
        else:
            print(f"  Content: {repr(msg.content)}")
        if hasattr(msg, "tool_calls") and msg.tool_calls:
            print(f"  Tool Calls: {msg.tool_calls}")
        if hasattr(msg, "tool_call_id") and msg.tool_call_id:
            print(f"  Tool Call ID: {msg.tool_call_id}")
    print("======================\n")

    response = llm_with_tools.invoke(llm_input)

    # Print the raw LLM response for debugging
    print("\n--- LLM Response ---")
    print(f"Content: {repr(response.content)}")
    if hasattr(response, "tool_calls") and response.tool_calls:
        print(f"Tool Calls: {response.tool_calls}")
    print("--------------------\n")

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