from fastapi import FastAPI
from pydantic import BaseModel
import joblib
import numpy as np

app = FastAPI(title="Fraud Detection Model API", version="1.0")

# Step 1: Define what a claim looks like
class ClaimData(BaseModel):
    claim_amount: float
    claimant_age: int
    previous_claims: int

# Step 2: Load the trained model when the app starts
model = joblib.load("app/models/fraud_lr.joblib")

# Step 3: Define the /health route
@app.get("/health")
def health_check():
    return {"status": "ok", "model_version": "1.0.0"}

# Step 4: Define the /predict route
@app.post("/predict")
def predict(data: ClaimData):
    X = np.array([[data.claim_amount, data.claimant_age, data.previous_claims]])
    probability = float(model.predict_proba(X)[0][1])  # probability of fraud
    return {"probability": probability, "model_version": "1.0.0"}
