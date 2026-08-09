import express from "express";
import path from "node:path";
import { fileURLToPath } from "node:url";
import apiRouter from "./src/routes/api.js";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const app = express();

app.use(express.json({ limit: "1mb" }));
app.use("/api", apiRouter);
app.use(express.static(path.join(__dirname, "public")));

// eslint-disable-next-line no-unused-vars
app.use((err, req, res, next) => {
  console.error(err);
  res.status(500).json({ error: "Sunucu hatasi olustu." });
});

const PORT = process.env.PORT || 3000;
app.listen(PORT, () => {
  console.log(`Spor Toto Asistan http://localhost:${PORT} adresinde calisiyor`);
});
