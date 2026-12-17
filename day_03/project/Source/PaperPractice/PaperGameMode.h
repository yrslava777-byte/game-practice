#pragma once

#include "CoreMinimal.h"
#include "GameFramework/GameModeBase.h"
#include "PaperGameMode.generated.h"

class APaperProp;

UCLASS()
class PAPERPRACTICE_API APaperGameMode : public AGameModeBase
{
    GENERATED_BODY()

public:
    APaperGameMode();

protected:
    virtual void BeginPlay() override;

    UPROPERTY(EditDefaultsOnly, Category = "Paper")
    TSubclassOf<APaperProp> RuntimePropClass;

    UPROPERTY(EditDefaultsOnly, Category = "Paper")
    FVector RuntimePropLocation = FVector(760.f, 60.f, 0.f);
};
