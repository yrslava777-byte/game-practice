#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Character.h"
#include "PaperEnemy.generated.h"

class UPaperFlipbookComponent;
class UPaperFlipbook;
class UHealthComponent;

UCLASS()
class PAPERPRACTICE_API APaperEnemy : public ACharacter
{
    GENERATED_BODY()

public:
    APaperEnemy();

    virtual void Tick(float DeltaSeconds) override;

protected:
    virtual void BeginPlay() override;
    virtual void NotifyActorBeginOverlap(AActor* OtherActor) override;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Paper")
    TObjectPtr<UPaperFlipbookComponent> Flipbook;

    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Health")
    TObjectPtr<UHealthComponent> Health;

    UPROPERTY(EditAnywhere, Category = "Patrol", meta = (ClampMin = "0.0"))
    float PatrolDistance = 300.f;

    UPROPERTY(EditAnywhere, Category = "Patrol", meta = (ClampMin = "0.0"))
    float PatrolSpeed = 200.f;

    UPROPERTY(EditAnywhere, Category = "Combat", meta = (ClampMin = "0.0"))
    float ContactDamage = 15.f;

    UPROPERTY(EditAnywhere, Category = "Combat", meta = (ClampMin = "0.0"))
    float DamageCooldown = 0.8f;

private:
    FVector StartLocation = FVector::ZeroVector;
    bool bGoingRight = true;
    float CooldownLeft = 0.f;
};
