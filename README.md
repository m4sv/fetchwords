# README #

This is the shared-state backend of the KodeNames And Dragons repo located atat https://github.com/elmassivo/KodeNames.

The current version is still being tweaked, but when it's released it will be found at or around http://m4sv.com/etc/codenames.html

### Features ###

* Shares state and sessions between players
	* Players can change game boards and all visible changes are propogated between players.
* States are joined by short URL string
* Straightforward swagger UI for UI implementation around backend features
* Handles way more players simmulataneously than will probably ever play.

### How to set up locally ###

* Pull, restore nuget packages, and build
* Set default page to the game's html page