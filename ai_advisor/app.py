from fastapi import FastAPI, Body
import openai, os

app = FastAPI()

# Make sure to set your OpenAI API key as an environment variable later
openai.api_key = os.getenv("OPENAI_API_KEY")

@app.post("/analyze")
async def analyze(data: dict = Body(...)):
    spending = data.get("spending_summary", "")
    prompt = f"Analyze this spending pattern and suggest saving ideas: {spending}"
    response = openai.ChatCompletion.create(
        model="gpt-4-turbo",
        messages=[{"role": "user", "content": prompt}]
    )
    return {"advice": response.choices[0].message.content}
