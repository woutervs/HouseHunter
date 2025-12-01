# HouseHunter
Without going to much in detail, this is a small CLI tool mainly created for when I was househunting.
You might enjoy something like this if you quickly try to figure out how far common locations are from a potential new address.

# Usage:
Since this uses cocona you can set environment variables or an appsettings.json file containing an api-key for openrouteservice.org.
You will also need a locations.json file next to the exe.

# locations.json
[{"Id":"Some name","Address":"Some addresss","Latitude":99.0,"Longitude":1.0}]

# CLI
The CLI is very basic you can add locations with the locations command.
And you can hunt.

calculator locations add "address" -n "Name"
calculator locations remove "Name"
calculator hunt "The to be hunted address"
