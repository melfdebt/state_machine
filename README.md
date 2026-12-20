# Машина состояний

## Описание проекта

Проект демонстрирует применение паттерна **State (Состояние)** для управления поведением противника в трёхмерной игре на Godot Engine 4.7 с использованием C# и .NET.

Противник управляется конечным автоматом и переключается между пятью состояниями: патрулированием, преследованием, атакой, отступлением и восстановлением здоровья.

## Компоненты

- **State** — абстрактный базовый класс состояний. Определяет методы входа, обновления и выхода из состояния.
- **StateMachine** — хранит текущее состояние и выполняет переходы между состояниями.
- **Enemy** — управляет поведением противника, его перемещением и обнаружением игрока.
- **EnemyHealth** — отвечает за здоровье противника, получение урона и восстановление.
- **Player** — реализует управление и атаку игрока.
- **PlayerHealth** — отвечает за здоровье игрока и обработку получаемого урона.
- **PatrolState, ChaseState, AttackState, RetreatState, RecoverState** — классы, реализующие отдельные состояния противника и условия переходов между ними.

## UML-диаграмма

[Открыть UML-диаграмму классов](class_diagramm_states.drawio.svg).

## Установка и запуск

1. Установить Godot Engine 4.7 с поддержкой .NET и соответствующий .NET SDK.
2. Клонировать репозиторий:

   ```bash
   git clone https://github.com/melfdebt/state_machine.git
   ```

3. Открыть в Godot файл `project.godot`, расположенный в каталоге `state-machine-lab`.
4. Дождаться импорта ресурсов и сборки C#-проекта.
5. Запустить проект клавишей **F5**.

## Структура каталогов

```text
state_machine/
├── README.md
├── class_diagramm_states.drawio.svg
└── state-machine-lab/
    ├── project.godot
    ├── state_machine_lab.csproj
    ├── state_machine_lab.sln
    ├── icon.svg
    ├── scenes/
    │   ├── main.tscn
    │   ├── enemy.tscn
    │   └── player.tscn
    └── scripts/
        ├── core/
        │   ├── State.cs
        │   └── StateMachine.cs
        ├── enemy/
        │   ├── Enemy.cs
        │   └── EnemyHealth.cs
        ├── states/
        │   ├── PatrolState.cs
        │   ├── ChaseState.cs
        │   ├── AttackState.cs
        │   ├── RetreatState.cs
        │   └── RecoverState.cs
        ├── Player.cs
        └── PlayerHealth.cs
```

## Сцены

### Main — `scenes/main.tscn`

Главная сцена проекта. Содержит игровую арену, экземпляры игрока и противника, точки патрулирования, камеру, освещение и окружение.

### Enemy — `scenes/enemy.tscn`

Сцена противника на основе `CharacterBody3D`. Включает визуальную модель, коллизию, область обнаружения игрока, узел машины состояний и компонент здоровья `EnemyHealth`.

### Player — `scenes/player.tscn`

Сцена игрока на основе `CharacterBody3D`. Включает визуальную модель, коллизию и компонент здоровья `PlayerHealth`.
