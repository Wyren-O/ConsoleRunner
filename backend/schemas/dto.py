from pydantic import BaseModel
from typing import List

class CropDto(BaseModel):
    X: int
    Y: int
    Stage: int
    IsMutated: bool
    
class SaveGameDto(BaseModel):
    PlayerX: int
    PlayerY: int
    Score: int
    Name: str = "Unknown Farmer"
    Crops: List[CropDto]