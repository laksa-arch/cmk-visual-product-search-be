# ProductSearch API

Backend API untuk pencarian produk menggunakan gambar. Menerima gambar dari FE, meneruskannya ke `ml-service` (`POST http://localhost:8000/search/image`), lalu mencocokkan hasilnya (`model_id` dari ml-service = kolom `model_code` di database) untuk mengembalikan daftar produk ke FE.

## Struktur 7 Layer

| Layer | Project | Tanggung jawab |
|---|---|---|
| Presentation | `ProductSearch.Api` | Controller, Program.cs (composition root), Swagger |
| Application/Service | `ProductSearch.Application` | Orkestrasi use case: validasi → panggil ml-service → cari produk → susun response |
| Domain | `ProductSearch.Domain` | Entity murni (`Model`) |
| Repository | `ProductSearch.Repository` | Abstraksi & implementasi akses data (query berdasarkan `model_code`) |
| Infrastructure | `ProductSearch.Infrastructure` | `AppDbContext` (EF Core), `MlServiceClient` (HTTP client ke ml-service), DI wiring |
| DTO/Mapping | `ProductSearch.Dto` | DTO request/response, DTO bentuk response ml-service, mapping Entity → DTO |
| Cross-cutting | `ProductSearch.Common` | Custom exceptions, global exception middleware, options, wrapper error response |

## Alur Request

```
FE --(multipart/form-data, field "image")--> POST /api/imagesearch
  -> ImageSearchController        (Presentation)
     -> ProductSearchService      (Application)
        -> MlServiceClient        (Infrastructure) --> POST http://localhost:8000/search/image
        <- MlSearchSuccessResponse / MlServiceValidationException
        -> ModelRepository        (Repository) : WHERE model_code IN (...)
     <- ProductSearchResponse
  <- 200 OK (found + products[]) / 400 / 502
```

### Penanganan kasus khusus

- **4a - Gambar tidak dikirim**: `ImageRequiredException` → middleware mengembalikan `400 Bad Request` dengan pesan error.
- **6a - `found: false` dari ml-service**: response ke FE `{ "found": false, "totalMatches": 0, "products": [] }`.
- **6b - ml-service mengembalikan error**:
  - Validation error (skema `detail`) → `MlServiceValidationException` → `400 Bad Request` berisi daftar pesan error.
  - ml-service tidak bisa dihubungi / error server → `MlServiceUnavailableException` → `502 Bad Gateway`.
- **Pencarian produk**: dilakukan berdasarkan **`model_code`**, bukan primary key `id`, karena `model_id` dari ml-service merepresentasikan `model_code` (1 model = 1 characteristic di database ini).

## Menjalankan

1. Buat database `db_local` dan jalankan `db/schema.sql`.
2. Sesuaikan `src/ProductSearch.Api/appsettings.json`:
   - `ConnectionStrings:DefaultConnection`
   - `MlService:BaseUrl` (default `http://localhost:8000`)
3. Pastikan `ml-service` berjalan di `localhost:8000`.
4. Jalankan:
   ```bash
   dotnet restore
   dotnet run --project src/ProductSearch.Api
   ```
5. Endpoint: `POST /api/imagesearch` — body `form-data`, field `image` berisi file gambar.

## Contoh Response Sukses

```json
{
  "found": true,
  "totalMatches": 2,
  "products": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "modelCode": "125",
      "name": "Contoh Produk A",
      "charCode": "RED-01",
      "imageUrl": "https://example.com/images/125.jpg",
      "confidence": 0.96
    }
  ]
}
```

## Contoh Response Error (gambar tidak dikirim / ml-service error)

```json
{
  "message": "Gambar wajib diunggah.",
  "details": null
}
```
