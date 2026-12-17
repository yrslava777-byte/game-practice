#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "PaperPickup.generated.h"

class UPaperSpriteComponent;
class UPaperSprite;
class USphereComponent;

UCLASS()
class PAPERPRACTICE_API APaperPickup : public AActor
{
    GENERATED_BODY()

public:
    APaperPickup();

    virtual void OnConstruction(const FTransform& Transform) override;

protected:
    virtual void NotifyActorBeginOverlap(AActor* OtherActor) override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Paper")
    TObjectPtr<UPaperSpriteComponent> Sprite;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Paper")
    TObjectPtr<USphereComponent> PickupZone;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Pickup")
    TObjectPtr<UPaperSprite> SpriteAsset;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Pickup", meta = (ClampMin = "1"))
    int32 ScoreValue = 1;

    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Pickup")
    bool bDestroyOnPickup = true;
};
