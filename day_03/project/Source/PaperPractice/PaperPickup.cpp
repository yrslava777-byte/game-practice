#include "PaperPickup.h"

#include "Components/SphereComponent.h"
#include "PaperHero.h"
#include "PaperSprite.h"
#include "PaperSpriteComponent.h"

APaperPickup::APaperPickup()
{
    PrimaryActorTick.bCanEverTick = false;

    PickupZone = CreateDefaultSubobject<USphereComponent>(TEXT("PickupZone"));
    PickupZone->InitSphereRadius(40.f);
    PickupZone->SetCollisionEnabled(ECollisionEnabled::QueryOnly);
    PickupZone->SetCollisionResponseToAllChannels(ECR_Ignore);
    PickupZone->SetCollisionResponseToChannel(ECC_Pawn, ECR_Overlap);
    PickupZone->SetGenerateOverlapEvents(true);
    RootComponent = PickupZone;

    Sprite = CreateDefaultSubobject<UPaperSpriteComponent>(TEXT("Sprite"));
    Sprite->SetupAttachment(PickupZone);
    Sprite->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    Sprite->SetCastShadow(false);
}

void APaperPickup::OnConstruction(const FTransform& Transform)
{
    Super::OnConstruction(Transform);

    if (Sprite && SpriteAsset)
    {
        Sprite->SetSprite(SpriteAsset);
    }
}

void APaperPickup::NotifyActorBeginOverlap(AActor* OtherActor)
{
    Super::NotifyActorBeginOverlap(OtherActor);

    if (APaperHero* Hero = Cast<APaperHero>(OtherActor))
    {
        Hero->AddCoins(ScoreValue);

        if (bDestroyOnPickup)
        {
            Destroy();
        }
    }
}
