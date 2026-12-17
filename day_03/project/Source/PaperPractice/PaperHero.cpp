#include "PaperHero.h"

#include "Camera/CameraComponent.h"
#include "Components/CapsuleComponent.h"
#include "EnhancedInputComponent.h"
#include "EnhancedInputSubsystems.h"
#include "GameFramework/CharacterMovementComponent.h"
#include "GameFramework/PlayerController.h"
#include "Engine/LocalPlayer.h"
#include "Engine/World.h"
#include "HealthComponent.h"
#include "InputActionValue.h"
#include "PaperFlipbook.h"
#include "PaperFlipbookComponent.h"
#include "GameFramework/SpringArmComponent.h"

APaperHero::APaperHero()
{
    PrimaryActorTick.bCanEverTick = true;

    // Капсула: ширина под спрайт, высота — под рост персонажа
    GetCapsuleComponent()->InitCapsuleSize(30.f, 60.f);

    // Движение в плоскости X–Z: никакой «глубины»
    UCharacterMovementComponent* Move = GetCharacterMovement();
    Move->bConstrainToPlane = true;
    Move->bSnapToPlaneAtStart = true;
    Move->SetPlaneConstraintNormal(FVector(0.f, 1.f, 0.f));
    Move->MaxWalkSpeed = 600.f;
    Move->JumpZVelocity = 900.f;
    JumpMaxHoldTime = 0.15f;
    Move->AirControl = 0.6f;
    Move->GravityScale = 1.75f;

    // Камера не крутится за мышью: это сайдскроллер
    bUseControllerRotationYaw = false;

    GetCapsuleComponent()->SetGenerateOverlapEvents(true);   // важно для подбора монет

    Flipbook = CreateDefaultSubobject<UPaperFlipbookComponent>(TEXT("Flipbook"));
    Flipbook->SetupAttachment(RootComponent);
    // Корень ACharacter — центр капсулы (полувысота 60). Пивот Bottom Center,
    // поэтому опускаем спрайт на 60 см, чтобы ноги стояли на земле.
    Flipbook->SetRelativeLocation(FVector(0.f, 0.f, -60.f));
    Flipbook->SetRelativeScale3D(FVector(2.f));
    Flipbook->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    Flipbook->SetCastShadow(false);

    CameraBoom = CreateDefaultSubobject<USpringArmComponent>(TEXT("CameraBoom"));
    CameraBoom->SetupAttachment(RootComponent);
    CameraBoom->TargetArmLength = 1000.f;
    CameraBoom->bDoCollisionTest = false;
    CameraBoom->bUsePawnControlRotation = false;
    // Yaw = -90°: камера смотрит вдоль -Y, экранный «вправо» = +X
    CameraBoom->SetRelativeRotation(FRotator(0.f, -90.f, 0.f));

    SideViewCamera = CreateDefaultSubobject<UCameraComponent>(TEXT("SideViewCamera"));
    SideViewCamera->SetupAttachment(CameraBoom);
    SideViewCamera->ProjectionMode = ECameraProjectionMode::Orthographic;
    // 1920 экранных пикселей при увеличении ×2 дают ширину 960 см.
    SideViewCamera->OrthoWidth = 960.f;
    SideViewCamera->bUsePawnControlRotation = false;

}

void APaperHero::OnConstruction(const FTransform& Transform)
{
    Super::OnConstruction(Transform);

    // Применяется и в редакторе: удобно подбирать стартовую анимацию
    if (Flipbook && IdleFlipbook)
    {
        Flipbook->SetFlipbook(IdleFlipbook);
        CurrentFlipbook = IdleFlipbook;
    }
}

void APaperHero::PostInitializeComponents()
{
    Super::PostInitializeComponents();

    if (GetWorld() && GetWorld()->IsGameWorld() && !Health)
    {
        Health = NewObject<UHealthComponent>(this, TEXT("RuntimeHealth"));
        Health->RegisterComponent();
    }
}

void APaperHero::BeginPlay()
{
    Super::BeginPlay();

    if (Health)
    {
        Health->OnHealthChanged.AddDynamic(this, &APaperHero::HandleHealthChanged);
        Health->OnDied.AddDynamic(this, &APaperHero::HandleDied);
    }

    Flipbook->OnFinishedPlaying.AddDynamic(this, &APaperHero::HandleFlipbookFinished);
    ApplyDefaultMappingContext();
    PlayFlipbook(IdleFlipbook, true);
}

void APaperHero::PossessedBy(AController* NewController)
{
    Super::PossessedBy(NewController);

    // Контроллер может появиться после BeginPlay: страхуемся и здесь
    ApplyDefaultMappingContext();
}

void APaperHero::ApplyDefaultMappingContext()
{
    if (APlayerController* PC = Cast<APlayerController>(GetController()))
    {
        if (UEnhancedInputLocalPlayerSubsystem* Subsystem =
            ULocalPlayer::GetSubsystem<UEnhancedInputLocalPlayerSubsystem>(PC->GetLocalPlayer()))
        {
            if (DefaultContext && !Subsystem->HasMappingContext(DefaultContext))
            {
                Subsystem->AddMappingContext(DefaultContext, 0);
            }
        }
    }
}

void APaperHero::SetupPlayerInputComponent(UInputComponent* PlayerInputComponent)
{
    Super::SetupPlayerInputComponent(PlayerInputComponent);

    if (UEnhancedInputComponent* Input = Cast<UEnhancedInputComponent>(PlayerInputComponent))
    {
        if (MoveAction)
        {
            Input->BindAction(MoveAction, ETriggerEvent::Triggered, this, &APaperHero::Move);
        }
        if (JumpAction)
        {
            Input->BindAction(JumpAction, ETriggerEvent::Started, this, &APaperHero::StartJump);
            Input->BindAction(JumpAction, ETriggerEvent::Completed, this, &APaperHero::StopJump);
            Input->BindAction(JumpAction, ETriggerEvent::Canceled, this, &APaperHero::StopJump);
        }
    }
}

void APaperHero::Move(const FInputActionValue& Value)
{
    if (bIsDead)
    {
        return;
    }

    const FVector2D Axis = Value.Get<FVector2D>();
    if (FMath::IsNearlyZero(Axis.X))
    {
        return;
    }

    AddMovementInput(FVector::ForwardVector, Axis.X);
    UpdateFacing(Axis.X);
}

void APaperHero::StartJump()
{
    if (bIsDead || !CanJump())
    {
        return;
    }

    Jump();
}

void APaperHero::StopJump()
{
    StopJumping();
}

void APaperHero::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);

    UpdateAnimationState();
}

void APaperHero::UpdateAnimationState()
{
    if (bIsDead)
    {
        return;
    }

    const UCharacterMovementComponent* Move = GetCharacterMovement();
    const bool bFalling = Move->IsFalling();
    const float Speed = GetVelocity().Size2D();

    UPaperFlipbook* Desired = IdleFlipbook;

    if (bFalling)
    {
        Desired = GetVelocity().Z > 0.f ? JumpFlipbook : FallFlipbook;
    }
    else if (Speed > 10.f)
    {
        Desired = RunFlipbook;
    }

    if (Desired && Desired != CurrentFlipbook)
    {
        PlayFlipbook(Desired, !bFalling);
    }

    // Скорость бега подстраивает скорость анимации: нет «скольжения».
    // Для Idle/Run возвращаем 1.0, чтобы неподвижный герой не «замедлялся».
    if (!bFalling && Flipbook)
    {
        Flipbook->SetPlayRate(Speed > 10.f ? FMath::Clamp(Speed / 600.f, 0.6f, 1.6f) : 1.f);
    }
}

void APaperHero::PlayFlipbook(UPaperFlipbook* NewFlipbook, bool bLoop)
{
    if (!NewFlipbook || !Flipbook)
    {
        return;
    }

    CurrentFlipbook = NewFlipbook;
    Flipbook->Stop();
    Flipbook->SetFlipbook(NewFlipbook);
    Flipbook->SetLooping(bLoop);
    Flipbook->SetPlayRate(1.f);
    Flipbook->PlayFromStart();
}

void APaperHero::UpdateFacing(float Horizontal)
{
    if (FMath::IsNearlyZero(Horizontal) || !Flipbook)
    {
        return;
    }

    const bool bGoingRight = Horizontal > 0.f;
    Flipbook->SetRelativeRotation(FRotator(0.f, bGoingRight ? 0.f : 180.f, 0.f));
}

void APaperHero::AddCoins(int32 Amount)
{
    Coins += Amount;
}

void APaperHero::HandleHealthChanged(float NewHealth, float MaxHealth)
{
    // здесь позже появится связь с HUD
}

void APaperHero::HandleDied(AActor* DeadActor)
{
    if (bIsDead)
    {
        return;
    }

    bIsDead = true;
    DisableInput(Cast<APlayerController>(GetController()));
    GetCharacterMovement()->DisableMovement();
    PlayFlipbook(DeathFlipbook, false);
}

void APaperHero::HandleFlipbookFinished()
{
    if (CurrentFlipbook)
    {
        UE_LOG(LogTemp, Log, TEXT("Flipbook finished: %s"), *CurrentFlipbook->GetName());
    }
}
