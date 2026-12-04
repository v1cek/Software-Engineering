# Лабораторна робота №21

Комбінація патернів: побудова архітектури ігрової системи

## Мета

Поєднати Singleton, Observer, Factory, State, Command і Facade в одній сцені.

## Запуск

Відкрийте цю папку як проєкт у Unity 6000.6.12f1.
У Project відкрийте потрібну сцену з `Assets/Scenes` ([Lab21_GameArchitecture](Assets/Scenes/Lab21_GameArchitecture.unity)) та натисніть Play.

Натисніть Spawn enemy, Move player right та Undo last action. Перевірте переходи Patrol → Attack → Patrol.

## Результат

Фабрика створила трьох Goblin. Перший Goblin перейшов з Patrol до Attack після руху гравця до X = 1. Undo відновив X = 0, а Goblin повернувся в Patrol.

[Звіт з кодом і результатами](Report.docx)
