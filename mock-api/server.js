const express = require('express');
const cors = require('cors');
const crypto = require('crypto');

// In-memory storage
const users = new Map();
const tokens = new Map();

function makeId() {
  return crypto.randomBytes(8).toString('hex');
}

function makeToken() {
  return crypto.randomBytes(24).toString('hex');
}

// ─── Gateway (port 5000) ───────────────────────────────────────────────────

const gateway = express();
gateway.use(cors());
gateway.use(express.json());

// POST /api/joueur/inscription
gateway.post('/api/joueur/inscription', (req, res) => {
  const { email, password, username } = req.body;
  if (!email || !password || !username)
    return res.json({ success: false, message: 'Champs manquants' });
  if (users.has(email))
    return res.json({ success: false, message: 'Email déjà utilisé' });

  const userId = makeId();
  users.set(email, { userId, username, email, password,
    scoreTotal: 0, bestScore: 0, level: 1,
    lives: 3, gamesPlayed: 0, xpCurrent: 0, xpMax: 100, banned: false });

  console.log(`[gateway] inscription: ${username} <${email}>`);
  res.json({ success: true, message: 'Compte créé', userId, username });
});

// POST /api/auth/login
gateway.post('/api/auth/login', (req, res) => {
  const { email, password } = req.body;
  const user = users.get(email);
  if (!user || user.password !== password)
    return res.json({ success: false, message: 'Email ou mot de passe incorrect' });

  const token = makeToken();
  tokens.set(token, email);

  console.log(`[gateway] login: ${user.username}`);
  res.json({ success: true, token, userId: user.userId, username: user.username, message: 'Connexion réussie' });
});

// GET /api/menu/profil/:userId
gateway.get('/api/menu/profil/:userId', (req, res) => {
  const { userId } = req.params;
  const user = [...users.values()].find(u => u.userId === userId);
  if (!user)
    return res.status(404).json({ success: false, message: 'Joueur introuvable' });

  res.json({
    PlayerName: user.username,
    email: user.email,
    scoreTotal: user.scoreTotal,
    bestScore: user.bestScore,
    level: user.level,
    lives: user.lives,
    gamesPlayed: user.gamesPlayed,
    XpCurrent: user.xpCurrent,
    xpMax: user.xpMax,
    banned: user.banned
  });
});

// POST /api/menu/score
gateway.post('/api/menu/score', (req, res) => {
  const { userId, score } = req.body;
  const user = [...users.values()].find(u => u.userId === userId);
  if (!user) return res.json({ success: false });

  user.scoreTotal += score;
  if (score > user.bestScore) user.bestScore = score;
  user.gamesPlayed += 1;
  console.log(`[gateway] score update: ${user.username} +${score}`);
  res.json({ success: true });
});

// POST /api/menu/signalement
gateway.post('/api/menu/signalement', (req, res) => {
  const { signalePar, joueurSignale, raison, description } = req.body;
  console.log(`[gateway] signalement: ${signalePar} → ${joueurSignale} (${raison})`);
  res.json({ success: true });
});

// ─── Legacy registration server (port 8081) ────────────────────────────────

const legacy = express();
legacy.use(cors());
legacy.use(express.json());

legacy.post('/api/joueur/inscription', (req, res) => {
  const { nom, email, motDePasse } = req.body;
  if (!nom || !email || !motDePasse)
    return res.status(400).json({ erreur: 'Champs manquants' });
  if (users.has(email))
    return res.status(409).json({ erreur: 'Email déjà utilisé' });

  const userId = makeId();
  users.set(email, { userId, username: nom, email, password: motDePasse,
    scoreTotal: 0, bestScore: 0, level: 1,
    lives: 3, gamesPlayed: 0, xpCurrent: 0, xpMax: 100, banned: false });

  console.log(`[legacy:8081] inscription: ${nom} <${email}>`);
  res.json({ success: true, message: 'Compte créé', userId });
});

// ─── Start both servers ────────────────────────────────────────────────────

gateway.listen(5000, () => console.log('Gateway API listening on :5000'));
legacy.listen(8081,  () => console.log('Legacy  API listening on :8081'));
