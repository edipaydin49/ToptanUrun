import { readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import path from "node:path";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const teamsPath = path.join(__dirname, "..", "data", "teams.json");
const bookmakersPath = path.join(__dirname, "..", "data", "bookmakers.json");

let cachedTeams = null;
let cachedBookmakers = null;

export function getTeamCatalog() {
  if (!cachedTeams) {
    cachedTeams = JSON.parse(readFileSync(teamsPath, "utf-8")).teams;
  }
  return cachedTeams;
}

export function getBookmakerPresets() {
  if (!cachedBookmakers) {
    cachedBookmakers = JSON.parse(readFileSync(bookmakersPath, "utf-8")).presets;
  }
  return cachedBookmakers;
}
