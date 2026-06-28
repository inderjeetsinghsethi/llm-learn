from core.graph import graph


# ----------------------------------------
# Persistent thread config
# ----------------------------------------

config = {
    "configurable": {
        "thread_id": "enterprise_user_2"
    }
}


# ----------------------------------------
# Chat loop
# ----------------------------------------

def run():
    print("\nEnterprise ReAct Agent Started")
    print("Type 'exit' to quit\n")

    while True:
        user_input = input("You: ").strip()

        if user_input.lower() == "exit":
            print("Session ended.")
            break

        try:
            result = graph.invoke(
                {
                    "messages": [
                        ("user", user_input)
                    ]
                },
                config=config
            )

            assistant_message = result["messages"][-1]
            content = assistant_message.content
            if isinstance(content, list):
                text_parts = []
                for part in content:
                    if isinstance(part, str):
                        text_parts.append(part)
                    elif isinstance(part, dict) and part.get("type") == "text":
                        text_parts.append(part.get("text", ""))
                content = "".join(text_parts)

            print("\nAssistant:")
            print(content)
            print()

        except Exception as e:
            print(f"\nError: {str(e)}\n")


if __name__ == "__main__":
    run()