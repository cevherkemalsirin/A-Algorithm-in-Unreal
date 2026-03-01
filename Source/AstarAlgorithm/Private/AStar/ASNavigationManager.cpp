// Fill out your copyright notice in the Description page of Project Settings.


#include "AStar/ASNavigationManager.h"
#include "Components/ArrowComponent.h"
#include "Components/BillboardComponent.h"

// Sets default values
AASNavigationManager::AASNavigationManager()
{
	PrimaryActorTick.bCanEverTick = true;
	arrowComponent = CreateDefaultSubobject<UArrowComponent>(TEXT("ArrowComponent"));
	billboardComponent = CreateDefaultSubobject<UBillboardComponent>(TEXT("BillboardComponent"));
	childActorComponent = CreateDefaultSubobject<UChildActorComponent>(TEXT("ChildActorComponent"));

}

// Called when the game starts or when spawned
void AASNavigationManager::BeginPlay()
{
	Super::BeginPlay();
	
}

// Called every frame
void AASNavigationManager::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);

}

