-- Script pour insérer un utilisateur de test
-- Le mot de passe est "admin123" hashé avec SHA256

USE FrozenInventoryDB;

-- Insérer un utilisateur administrateur de test
INSERT INTO Utilisateurs (Nom, Login, MotDePasseHash, TypeCompte, Actif, DateCreation)
VALUES (
    'Administrateur',
    'admin',
    '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', -- admin123 hashé avec SHA256
    'Admin',
    1,
    GETDATE()
);

-- Insérer quelques villes de test
INSERT INTO Villes (NomVille) VALUES 
('Casablanca'),
('Rabat'),
('Marrakech'),
('Fès'),
('Tanger');

-- Insérer quelques produits de test
INSERT INTO Produits (Nom, PrixStockageParSemaine, TauxTVA, DateCreation) VALUES 
('Saumon fumé', 50.00, 20.00, GETDATE()),
('Fromage Brie', 30.00, 20.00, GETDATE()),
('Crème fraîche', 25.00, 20.00, GETDATE()),
('Beurre doux', 20.00, 20.00, GETDATE());

-- Insérer quelques frégons de test
INSERT INTO Fregons (Nom, DateCreation) VALUES 
('Frégo Principal', GETDATE()),
('Frégo Secondaire', GETDATE());

-- Insérer quelques zones de test
INSERT INTO Zones (NomZone, FregonID, DateCreation) VALUES 
('Zone A', 1, GETDATE()),
('Zone B', 1, GETDATE()),
('Zone C', 2, GETDATE());

PRINT 'Données de test insérées avec succès!';
PRINT 'Utilisateur: admin';
PRINT 'Mot de passe: admin123';
