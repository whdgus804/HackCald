using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    DragManager dragManager;
    public DragManager DragManager
    {
        get
        {
            if(dragManager == null)
                dragManager = FindAnyObjectByType<DragManager>();
            return dragManager;
        }
        
    }

    CardDataBase cardDatabase;
    public CardDataBase CardDatabase
    {
        get
        {
            if(cardDatabase == null)
                cardDatabase= FindAnyObjectByType<CardDataBase>();
            return cardDatabase;
        }
    }

    CardUseManager cardUseManager;
    public CardUseManager CardUseManager
    {
        get
        {
            if(cardUseManager == null)
                cardUseManager = FindAnyObjectByType<CardUseManager>();
            return cardUseManager;
        }
    }

    HandCardManager handCardManager;
    public HandCardManager HandCardManager
    {
        get
        {
            if(handCardManager == null)
                handCardManager = FindAnyObjectByType<HandCardManager>();
            return handCardManager;
        }
    }

    CladCardDataBase cladCardDatabase;
    public CladCardDataBase CladCardDatabase
    {
        get
        {
            if (cladCardDatabase == null)
                cladCardDatabase = FindAnyObjectByType<CladCardDataBase>();
            return cladCardDatabase;
        }
    }
    TrunManager trunManager;
    public TrunManager TrunManager
    {
        get
        {
            if(trunManager == null)
                trunManager= FindAnyObjectByType<TrunManager>();
            return trunManager;
        }
    }

    GridRepositionManager gridRepositionManager;
    public GridRepositionManager GridRepositionManager
    {
        get
        {
            if(gridRepositionManager == null)
                gridRepositionManager = FindAnyObjectByType<GridRepositionManager>();
            return gridRepositionManager;
        }
    }

    CheckGridTile checkGridTile;
    public CheckGridTile CheckGridTile
    {
        get
        {
            if(checkGridTile == null)
                checkGridTile = FindAnyObjectByType<CheckGridTile>();
            return checkGridTile;
        }
    }
    GridManager gridManager;
    public GridManager GridManager
    {
        get
        {
            if( gridManager == null)
                gridManager = FindAnyObjectByType<GridManager>();
            return gridManager;
        }
    }
    TileClickManager tileClickManager;
    public TileClickManager TileClickManager
    {
        get
        {
            if(tileClickManager == null)
                tileClickManager= FindAnyObjectByType<TileClickManager>();
            return tileClickManager;
        }
    }
    PlayerHitDamage playerHitDamage;
    public PlayerHitDamage PlayerHitDamage
    {
        get
        {
            if(playerHitDamage == null)
                playerHitDamage = FindAnyObjectByType<PlayerHitDamage>();
            return playerHitDamage;
        }
    }
}
