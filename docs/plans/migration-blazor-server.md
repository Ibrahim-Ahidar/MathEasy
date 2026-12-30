# Migration de MathEasy vers Blazor Server

## Objectif
Passer l'application Razor Pages (net8.0) en Blazor Server sans perdre de fonctionnalité, et lui ajouter la base SQL Server MathEasyDB demandée par l'énoncé.

## Périmètre
- Pages existantes conservées avec les mêmes routes : `/`, `/Privacy`, `/Error`, `/Algebre/NombresComplexes`, `/Calculatrices/EtudeFonction`, `/Calculatrices/EtudeParabolique`.
- Logique de calcul déplacée telle quelle des PageModel vers des services.
- Base : Students, Chapters, Exercises, Attempts, StudentAnswers, procédure RechercherUneTable.
- Pages liées à la base : étudiants, chapitres, exercices (réponse et correction), progression.

Hors périmètre : authentification, autres modules de la figure 1 qui n'existent pas dans le code d'origine.

## Approche
Projet Blazor Web App en rendu serveur interactif, EF Core + SQL Server, IDbContextFactory, migrations EF.
Rejeté : Blazor WebAssembly (l'énoncé demande Blazor Server) ; réécriture dans un autre dépôt (perd l'historique).

## Relations
- Chapter 1-n Exercise (cascade)
- Student 1-n Attempt (cascade), Chapter 1-n Attempt (restrict)
- Attempt 1-n StudentAnswer (cascade), Exercise 1-n StudentAnswer (restrict)
Restrict évite les chemins de cascade multiples refusés par SQL Server.

## Cas limites
a = 0 pour la parabole ; discriminant nul ou négatif ; module nul d'un complexe ; culture fr-FR (virgule décimale) qui casse les coordonnées SVG d'origine ; base indisponible ; réponse vide ; suppression d'un chapitre qui a des tentatives.

## Phases et preuves
1. Pages migrées : build sans erreur, mêmes résultats que l'application d'origine sur les mêmes entrées.
2. Base : migration appliquée sur SQL Server, tables et clés étrangères visibles.
3. Pages de données : une tentative complète créée dans le navigateur puis relue en base.
4. README : les commandes écrites sont celles exécutées.
