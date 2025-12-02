from services.crud import create_game_save
from fastapi import APIRouter, Depends
from schemas.dto import SaveGameDto
from sqlalchemy.ext.asyncio import AsyncSession
from db.database import get_db

router = APIRouter()

@router.post("/save")
async def save_game_endpoint(data: SaveGameDto, db: AsyncSession = Depends(get_db)):
    saved_game = await create_game_save(db, data)
    
    return {
        "status": "success",
        "save_id": saved_game.id,
        "crops_count": len(saved_game.crops)
    }