from fastapi import FastAPI, Body
from openai import OpenAI
import os

app = FastAPI()

# Make sure to set your OpenAI API key as an environment variable later
client = OpenAI(api_key=os.getenv("OPENAI_API_KEY"))

@app.post("/analyze")
async def analyze(data: dict = Body(...)):
    spending = ", ".join([f"{k}: {v}" for k, v in data.items()])
    prompt = f"Analyze this spending pattern and suggest saving ideas: {spending}"
    response = client.chat.completions.create(
        model="gpt-4o-mini",  # You can use "gpt-4o" or "gpt-3.5-turbo" as well
        messages=[
            {"role": "system", "content": "You are a personal finance assistant."},
            {"role": "user", "content": prompt}
        ]
    )
    return {"advice": response.choices[0].message.content}
