from sqlalchemy.ext.asyncio import AsyncSession
from sqlalchemy import select
from models.save import GameSave, CropDb
from schemas.dto import SaveGameDto

async def create_game_save(db: AsyncSession, data: SaveGameDto) -> GameSave:
    new_save = GameSave(
        x=data.PlayerX,
        y=data.PlayerY,
        gold=data.Score,
        name=data.Name
    )
    
    list_of_crops = []
    for crop_dto in data.Crops:
        crop_db = CropDb(
            x=crop_dto.X,
            y=crop_dto.Y,
            stage=crop_dto.Stage,
            is_mutated=crop_dto.IsMutated,
        )
        list_of_crops.append(crop_db)
        
    new_save.crops = list_of_crops
    
    db.add(new_save)
    await db.commit()
    await db.refresh(new_save)
    
    return new_save