# BACKLOG — notes internes (français seul, hors doc bilingue)

# Attentes des hôtes (pp-toolkit)

- **`app-screen.json` en fichiers libres** (`contentFiles`, comme `controls.json` depuis 0.1.3). Sans ça, pp-toolkit
  maintient une copie `reference/controls/app-screen.json`, un script de synchro, un garde-fou et un endpoint de dump.
- **Relevés Studio portés dans la lib** : `ResettableControls` (44 contrôles, relevés sur le catalogue de 113 — les 5
  ajouts de 0.1.3 `ModernAvatarGroup`, `ModernCardGallery`, `ModernMetricCard`, `ModernPersona`, `Table` sont sans relevé),
  `SettableProperties`, et les codes ignorés par le rapport de l'hôte. Ce sont des faits sur le catalogue : relevés ici,
  ils ne restent pas périmés quand le catalogue bouge.
- **`PP_LANG` appliqué par la lib elle-même** (ou `UseTerminalLanguage()` rendu public). Aujourd'hui `I18n` est interne :
  un hôte qui n'appelle pas se retrouve avec les messages du système — anglais sur Linux, français sur Windows, mêmes apps.
- **Fixtures conformes au schéma pa.yaml officiel** : `ComponentLibraryUniqueName: LibTest` dans
  `fixtures/apps/Runtime/Src/Accueil.pa.yaml` (lignes 76 et 86) — la forme est `<publieur>_<nom>`. pp-toolkit verrouille
  ces deux écarts dans ses tests, ils se vident dès que le corpus corrige.
- Mineur : `ConnectorData.Load` refuse les réponses simulées en bloc (lève sur la première entrée) — une erreur par entrée
  serait plus exploitable par un hôte.
- Plus tard : énumérer les formules depuis le modèle du moteur plutôt que par le scan Node de l'hôte. Bloqué par les
  formules que la lib réécrit (`Items.Series1…9` des graphiques, `Order` des colonnes de tables) sans mapping des
  offsets vers le texte du YAML.
