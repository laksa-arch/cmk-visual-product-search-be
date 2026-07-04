-- Jalankan di database db_local
CREATE TABLE model (
    id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    model_code VARCHAR(16) NOT NULL,
    name VARCHAR(24) NOT NULL,
    char_code VARCHAR(16) NOT NULL,
    image_url VARCHAR(255) NOT NULL
);

-- index untuk mempercepat pencarian berdasarkan model_code (hasil dari ml-service)
CREATE INDEX IX_model_model_code ON model (model_code);
