import random
from datetime import datetime, timedelta

# -----------------------------
# Config
# -----------------------------
NUM_CUSTOMERS = 3000
NUM_CATEGORIES = 30
NUM_PRODUCTS = 1000
NUM_ORDERS = 20000
NUM_ORDER_ITEMS = 60000
NUM_PAYMENTS = 20000
NUM_SHIPMENTS = 20000
NUM_RETURNS = 5000
NUM_REVIEWS = 15000

random.seed(99)

# -----------------------------
# Categories
# -----------------------------
categories = []

for i in range(1, NUM_CATEGORIES + 1):
    categories.append({
        "category_id": i,
        "category_name": f"Category_{i}"
    })

# -----------------------------
# Customers
# -----------------------------
customers = []

for i in range(1, NUM_CUSTOMERS + 1):
    customers.append({
        "customer_id": i,
        "customer_name": f"Customer_{i}",
        "email": f"customer{i}@mail.com",
        "city": random.choice(
            ["New York", "Chicago", "Dallas", "Miami", "Seattle"]
        ),
        "signup_date": (
            datetime.now() - timedelta(days=random.randint(30, 1500))
        ).strftime("%Y-%m-%d")
    })

# -----------------------------
# Products
# -----------------------------
products = []

for i in range(1, NUM_PRODUCTS + 1):
    price = random.randint(20, 2000)

    products.append({
        "product_id": i,
        "product_name": f"Product_{i}",
        "category_id": random.randint(1, NUM_CATEGORIES),
        "price": price,
        "stock": random.randint(0, 500)
    })

# -----------------------------
# Orders
# -----------------------------
orders = []

for i in range(1, NUM_ORDERS + 1):
    orders.append({
        "order_id": i,
        "customer_id": random.randint(1, NUM_CUSTOMERS),
        "order_date": (
            datetime.now() - timedelta(days=random.randint(1, 365))
        ).strftime("%Y-%m-%d"),
        "status": random.choice(
            ["Pending", "Shipped", "Delivered", "Cancelled"]
        )
    })

# -----------------------------
# Order Items
# -----------------------------
order_items = []

for i in range(1, NUM_ORDER_ITEMS + 1):
    product_id = random.randint(1, NUM_PRODUCTS)
    quantity = random.randint(1, 5)

    order_items.append({
        "order_item_id": i,
        "order_id": random.randint(1, NUM_ORDERS),
        "product_id": product_id,
        "quantity": quantity
    })

# -----------------------------
# Payments
# -----------------------------
payments = []

for i in range(1, NUM_PAYMENTS + 1):
    payments.append({
        "payment_id": i,
        "order_id": i,
        "payment_method": random.choice(
            ["Card", "UPI", "NetBanking", "Wallet"]
        ),
        "payment_status": random.choice(
            ["Success", "Failed", "Refunded"]
        ),
        "amount": random.randint(50, 5000)
    })

# -----------------------------
# Shipments
# -----------------------------
shipments = []

for i in range(1, NUM_SHIPMENTS + 1):
    shipments.append({
        "shipment_id": i,
        "order_id": i,
        "carrier": random.choice(
            ["FedEx", "DHL", "UPS", "BlueDart"]
        ),
        "shipment_status": random.choice(
            ["Packed", "In Transit", "Delivered"]
        ),
        "delivery_days": random.randint(1, 10)
    })

# -----------------------------
# Returns
# -----------------------------
returns = []

for i in range(1, NUM_RETURNS + 1):
    returns.append({
        "return_id": i,
        "order_id": random.randint(1, NUM_ORDERS),
        "reason": random.choice(
            ["Damaged", "Wrong Item", "Late Delivery", "No Need"]
        ),
        "refund_amount": random.randint(20, 3000)
    })

# -----------------------------
# Reviews
# -----------------------------
reviews = []

for i in range(1, NUM_REVIEWS + 1):
    reviews.append({
        "review_id": i,
        "customer_id": random.randint(1, NUM_CUSTOMERS),
        "product_id": random.randint(1, NUM_PRODUCTS),
        "rating": random.randint(1, 5),
        "review_date": (
            datetime.now() - timedelta(days=random.randint(1, 365))
        ).strftime("%Y-%m-%d")
    })

# -----------------------------
# Quick Check
# -----------------------------
if __name__ == "__main__":
    import json
    import os

    print("Customers:", len(customers))
    print("Categories:", len(categories))
    print("Products:", len(products))
    print("Orders:", len(orders))
    print("Order Items:", len(order_items))
    print("Payments:", len(payments))
    print("Shipments:", len(shipments))
    print("Returns:", len(returns))
    print("Reviews:", len(reviews))

    # Save to JSON
    current_dir = os.path.dirname(os.path.abspath(__file__))
    output_path = os.path.join(current_dir, "ecommerce_data.json")

    data = {
        "customers": customers,
        "categories": categories,
        "products": products,
        "orders": orders,
        "order_items": order_items,
        "payments": payments,
        "shipments": shipments,
        "returns": returns,
        "reviews": reviews
    }

    print(f"Saving data to {output_path}...")
    with open(output_path, "w") as f:
        json.dump(data, f, indent=2)
    print("Data saved successfully!")