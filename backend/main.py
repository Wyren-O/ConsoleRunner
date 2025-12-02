from fastapi import FastAPI
from routers.save import router as router_save
from db.database import Base, engine

app = FastAPI()

@app.on_event("startup")
async def startup():
    async with engine.begin() as conn:
        await conn.run_sync(Base.metadata.create_all)
        
app.include_router(router_save)
