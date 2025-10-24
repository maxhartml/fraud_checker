import numpy as np
from sklearn.linear_model import LogisticRegression
from sklearn.preprocessing import StandardScaler
from sklearn.pipeline import Pipeline
import joblib

# Step 1: Create fake training data
# Each row = [claim_amount, claimant_age, previous_claims]
X = np.array([
    [200, 30, 0],
    [500, 45, 2],
    [1200, 25, 1],
    [10000, 40, 3],
    [7500, 60, 5],
])

# Labels (1 = fraud, 0 = legit)
y = np.array([0, 0, 0, 1, 1])

# Step 2: Create model pipeline (scaler + logistic regression)
model = Pipeline([
    ("scaler", StandardScaler()),
    ("lr", LogisticRegression())
])

# Step 3: Train the model
model.fit(X, y)

# Step 4: Save the model to disk
import os
os.makedirs("app/models", exist_ok=True)
joblib.dump(model, "app/models/fraud_lr.joblib")

print("✅ Model trained and saved successfully at app/models/fraud_lr.joblib")
