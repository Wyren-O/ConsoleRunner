from sqlalchemy.orm import Mapped, mapped_column, relationship
from sqlalchemy import ForeignKey
from db.database import Base
from typing import List

class GameSave(Base):
    __tablename__ = "game_saves"
    
    id: Mapped[int] = mapped_column(primary_key=True,index=True)
    name: Mapped[str] = mapped_column(nullable=False,index=True)
    
    x: Mapped[int] = mapped_column(default=0)
    y: Mapped[int] = mapped_column(default=0)
    gold: Mapped[int] = mapped_column(default=0)
    
    crops: Mapped[List["CropDb"]] = relationship(
        back_populates="owner",
        lazy="selectin",
        cascade="all, delete-orphan"
    )
    
class CropDb(Base):
    __tablename__ = "crops"
    
    id: Mapped[int] = mapped_column(primary_key=True,index=True)
    x: Mapped[int] = mapped_column()
    y: Mapped[int] = mapped_column()
    stage: Mapped[int] = mapped_column()
    is_mutated: Mapped[bool] = mapped_column(default=False)
    
    owner_id: Mapped[int] = mapped_column(ForeignKey("game_saves.id"))
    owner: Mapped["GameSave"] = relationship(back_populates="crops")
    
    