#include "PaperProp.h"
#include "PaperSpriteComponent.h"
#include "PaperSprite.h"

APaperProp::APaperProp()
{
    PrimaryActorTick.bCanEverTick = false;   // статичному пропу тик не нужен

    SpriteComponent = CreateDefaultSubobject<UPaperSpriteComponent>(TEXT("Sprite"));
    RootComponent = SpriteComponent;

    // В 2D-плоскости тень от DirectionalLight только мешает
    SpriteComponent->SetCastShadow(false);
    SpriteComponent->SetCollisionEnabled(ECollisionEnabled::QueryOnly);
    SpriteComponent->SetCollisionObjectType(ECC_WorldStatic);
}

void APaperProp::OnConstruction(const FTransform& Transform)
{
    Super::OnConstruction(Transform);
    if (SpriteComponent && SpriteAsset)
        SpriteComponent->SetSprite(SpriteAsset);   // применяется и в редакторе
}
