// Fill out your copyright notice in the Description page of Project Settings.


#include "AStar/ASGridPreview.h"
#include "Components/ChildActorComponent.h"

// Sets default values
AASGridPreview::AASGridPreview()
{
 	// Set this actor to call Tick() every frame.  You can turn this off to improve performance if you don't need it.
	PrimaryActorTick.bCanEverTick = true;

	childActorComponent = CreateDefaultSubobject<UChildActorComponent>(TEXT("ChildActorComponent"));

}

// Called when the game starts or when spawned
void AASGridPreview::BeginPlay()
{
	Super::BeginPlay();
	
}

// Called every frame
void AASGridPreview::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);

}

