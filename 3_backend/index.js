import express from 'express';
import cors from 'cors';
import db from './db.js';

const app = express();
const PORT = process.env.PORT || 3000;

app.use(cors());
app.use(express.json());
app.use(express.urlencoded({ extended: true }));

app.get('/api/ingatlan', async (req, res) => {
    try {
        const [rows] = await db.query(`
            SELECT r.id, r.description AS leiras, r.createAt AS hirdetesDatuma,
                   r.freeofcharge AS tehermentes, r.imageUrl AS kepUrl, r.area, r.rooms, r.floors, r.latlong,
                   c.id AS kategoriaId, c.name AS kategoriaNev
            FROM realestates r
            JOIN categories c ON r.categoryId = c.id
        `);

        const result = rows.map(row => ({
            id: row.id,
            kategoria: { id: row.kategoriaId, nev: row.kategoriaNev },
            leiras: row.leiras,
            hirdetesDatuma: row.hirdetesDatuma,
            tehermentes: !!row.tehermentes,
            ar: row.ar || null,
            kepUrl: row.kepUrl
        }));

        res.status(200).json(result);
    } catch (err) {
        console.error(err);
        res.status(500).send("Hiba történt a lekérdezés során.");
    }
});

app.post("/api/ingatlan", async (req, res) => {
    const { kategoria, leiras, hirdetesDatuma, tehermentes, ar, kepUrl, sellerId = 1 } = req.body;

    if (!kategoria || !leiras || !hirdetesDatuma || tehermentes === undefined || !ar || !kepUrl) {
        return res.status(400).send("Hiányos adatok.");
    }

    try {
        const [result] = await db.query(`
            INSERT INTO realestates (categoryId, sellerId, description, createAt, freeofcharge, imageUrl, area, rooms, floors) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
        `, [
            kategoria,
            sellerId,
            leiras,
            hirdetesDatuma,
            tehermentes ? 1 : 0,
            kepUrl,
            req.body.area || null,
            req.body.rooms || 1,
            req.body.floors || 0
        ]);

        res.status(201).json({ Id: result.insertId });
    } catch (err) {
        console.error(err);
        res.status(500).send("Hiba történt az adat beszúrása során.");
    }
}); 

app.delete("/api/ingatlan/:id", async (req, res) => {
    const { id } = req.params;

    try {
        const [result] = await db.query("DELETE FROM realestates WHERE id = ?", [id]);

        if (result.affectedRows === 0) {
            return res.status(404).send("Az ingatlan nem létezik.");
        }

        res.status(204).send();
    } catch (err) {
        console.error(err);
        res.status(500).send("Hiba történt a törlés során.");
    }
});

app.listen(PORT, () => {
    console.log(`Server is running on http://localhost:${PORT}`);
});