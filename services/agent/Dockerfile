FROM python:3.13-slim
WORKDIR /app
COPY . .
RUN pip install --no-cache-dir .
CMD ["uvicorn", "aiva_agent.main:app", "--host", "0.0.0.0", "--port", "5080"]

