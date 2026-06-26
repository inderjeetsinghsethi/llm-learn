from core.graph import graph


# ----------------------------------------
# Persistent thread config
# ----------------------------------------

config = {
    "configurable": {
        "thread_id": "enterprise_user_1"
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

            print("\nAssistant:")
            print(assistant_message.content)
            print()

        except Exception as e:
            print(f"\nError: {str(e)}\n")


if __name__ == "__main__":
    run()