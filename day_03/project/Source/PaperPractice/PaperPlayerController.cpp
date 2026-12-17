#include "PaperPlayerController.h"

APaperPlayerController::APaperPlayerController()
{
    // Курсор в игре не нужен: управление с клавиатуры и геймпада
    bShowMouseCursor = false;
}

void APaperPlayerController::BeginPlay()
{
    Super::BeginPlay();

    SetInputMode(FInputModeGameOnly());
}
