#include "PaperGameMode.h"

#include "Engine/World.h"
#include "PaperHero.h"
#include "PaperProp.h"
#include "PaperPlayerController.h"

APaperGameMode::APaperGameMode()
{
    DefaultPawnClass = APaperHero::StaticClass();
    PlayerControllerClass = APaperPlayerController::StaticClass();
}

void APaperGameMode::BeginPlay()
{
    Super::BeginPlay();

    if (RuntimePropClass)
    {
        GetWorld()->SpawnActor<APaperProp>(
            RuntimePropClass, RuntimePropLocation, FRotator::ZeroRotator);
    }
}
