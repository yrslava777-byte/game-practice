#pragma once

#include "CoreMinimal.h"
#include "GameFramework/Actor.h"
#include "PaperProp.generated.h"   // всегда последним include

class UPaperSpriteComponent;
class UPaperSprite;

UCLASS()
class PAPERPRACTICE_API APaperProp : public AActor
{
    GENERATED_BODY()

public:
    APaperProp();
    virtual void OnConstruction(const FTransform& Transform) override;

protected:
    // Видно и редактируется в Details, доступно в Blueprint
    UPROPERTY(VisibleAnywhere, BlueprintReadOnly, Category = "Paper")
    TObjectPtr<UPaperSpriteComponent> SpriteComponent;

    // Ссылка на ассет: перетаскивается мышью в Details
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category = "Paper")
    TObjectPtr<UPaperSprite> SpriteAsset;
};
