# SmartCart Backend - Quick Start Guide

## 🚀 Get Running in 5 Minutes

### Step 1: Clone & Navigate
```bash
cd C:\Users\Mirtalib.Amirli\source\repos\NextCart
```

### Step 2: Update Database Connection
Edit `SmartCartSystem/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=SmartCartDb_Dev;Trusted_Connection=true;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

**Note**: Change `.` to your SQL Server instance name if different (e.g., `LAPTOP-ABC\SQLEXPRESS`)

### Step 3: Create Database
```bash
cd SmartCartSystem
dotnet ef database update -c SmartCartDbContext
```

✅ Database created with seed data (1 store, 2 sample carts)

### Step 4: Run Application
```bash
dotnet run
```

✅ API starts at `http://localhost:5000`

### Step 5: Test It
Open browser: `http://localhost:5000/swagger`

---

## 📱 API Quick Test

### 1. Request OTP
```bash
curl -X POST "http://localhost:5000/api/v1/auth/request-otp" \
  -H "Content-Type: application/json" \
  -d '{
    "phoneNumber": "+994501234567",
    "storeCode": "DEMO-001"
  }'
```

**Response:**
```json
{
  "success": true,
  "requestId": "uuid-here",
  "expiresInSeconds": 600,
  "message": "OTP sent successfully"
}
```

### 2. Verify OTP
In development, check the debug output for the OTP code, or use any 6-digit code like `123456`.

```bash
curl -X POST "http://localhost:5000/api/v1/auth/verify-otp" \
  -H "Content-Type: application/json" \
  -d '{
    "phoneNumber": "+994501234567",
    "otpCode": "123456",
    "storeCode": "DEMO-001"
  }'
```

**Response:**
```json
{
  "success": true,
  "accessToken": "eyJhbGc...",
  "refreshToken": "eyJhbGc...",
  "user": {
    "id": "user-uuid",
    "phoneNumber": "+994501234567",
    "isVerified": true
  },
  "message": "OTP verified successfully"
}
```

💾 **Save the accessToken for next requests**

### 3. Borrow Cart
```bash
curl -X POST "http://localhost:5000/api/v1/carts/scan-borrow" \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN_HERE" \
  -d '{
    "qrData": "CART-001"
  }'
```

**Response:**
```json
{
  "success": true,
  "transactionId": "transaction-uuid",
  "cart": {
    "id": "cart-id",
    "cartCode": "CART-001",
    "label": "Cart 1",
    "status": 1
  },
  "borrowedAt": "2026-04-17T12:34:56.789Z",
  "message": "Cart borrowed successfully"
}
```

### 4. Prepare Return
```bash
curl -X POST "http://localhost:5000/api/v1/returns/prepare" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN_HERE"
```

**Response:**
```json
{
  "success": true,
  "returnToken": "eyJhbGc...",
  "returnQrPayload": "RETURN:uuid-here",
  "expiresAt": "2026-04-17T12:35:56.789Z",
  "expiresInSeconds": 60,
  "message": "Return token generated successfully"
}
```

### 5. Verify Return (Tablet)
```bash
curl -X POST "http://localhost:5000/api/v1/returns/verify" \
  -H "Content-Type: application/json" \
  -d '{
    "returnQrPayload": "RETURN:uuid-here",
    "deviceId": "TABLET-001"
  }'
```

**Response:**
```json
{
  "success": true,
  "cart": {
    "id": "cart-id",
    "cartCode": "CART-001",
    "label": "Cart 1"
  },
  "returnedAt": "2026-04-17T12:35:45.123Z",
  "message": "Cart return verified successfully"
}
```

---

## 🏗️ Project Structure at a Glance

```
src/
├── Domain/           ← Business entities (User, Cart, Transaction, etc.)
├── Application/      ← Use cases (Commands/Queries)
├── Persistence/      ← Database (DbContext, Migrations)
├── Infrastructure/   ← Services (JWT, OTP, etc.)
└── API/              ← REST endpoints (Controllers)
```

---

## 🔧 Environment Variables (Optional)

Create a `.env` file or set system variables:

```bash
JWT_ACCESS_SECRET=your-secret-key
JWT_REFRESH_SECRET=your-secret-refresh-key
RETURN_TOKEN_SECRET=your-secret-return-token-key
```

---

## 📊 Database Diagram (Key Relations)

```
Store (1) ──→ (Many) User
  ├─→ (Many) Cart
  ├─→ (Many) CartTransaction
  ├─→ (Many) Admin
  └─→ (Many) AuditLog

User (1) ──→ (Many) CartTransaction
User (1) ──→ (Many) UserSession
User (1) ──→ (Many) OtpRequest

Cart (1) ──→ (Many) CartTransaction
CartTransaction (1) ──→ (Many) ReturnToken
```

---

## 🎯 Key Constraints (Enforced)

| Rule | Enforcement |
|------|------------|
| One user = one active cart | Unique index + business logic |
| One cart = one active transaction | Foreign key + status check |
| Cart code is unique | Unique index on Cart.CartCode |
| User phone is unique per store | Unique index on (StoreId, PhoneNumberNormalized) |
| Return token is one-time use | Status flag + JWT signature |
| Admin email is unique | Unique index on Admin.Email |

---

## 🐛 Troubleshooting

### Issue: "Cannot connect to database"
**Solution**: Update `appsettings.Development.json` with correct SQL Server instance name
```bash
# List available SQL servers
sqlcmd -L
```

### Issue: "OtpService not found"
**Solution**: Make sure Infrastructure project is referenced in API project
```bash
# Already done, but verify:
ls SmartCartSystem/SmartCartSystem.csproj | grep Infrastructure
```

### Issue: "Migrations pending"
**Solution**: Apply pending migrations
```bash
cd SmartCartSystem
dotnet ef database update
```

### Issue: Port 5000 already in use
**Solution**: Change port in `Properties/launchSettings.json`
```json
"applicationUrl": "https://localhost:5001;http://localhost:5001"
```

---

## 📚 Next: Integration with Frontend

### Expected Frontend Flow

1. **Login Screen**
   - User enters phone
   - Frontend calls `POST /api/v1/auth/request-otp`
   - User enters OTP
   - Frontend calls `POST /api/v1/auth/verify-otp`
   - Store accessToken in localStorage/sessionStorage

2. **Home Screen**
   - Display user profile from `GET /api/v1/me` (optional)
   - Show "Scan Cart" & "Return" buttons

3. **Scan Cart**
   - Open camera
   - Scan QR code on cart
   - Extract cart code
   - Call `POST /api/v1/carts/scan-borrow` with QR data
   - Show success/error

4. **Return Cart**
   - User clicks "Return Cart"
   - Call `POST /api/v1/returns/prepare`
   - Display QR code from returnQrPayload
   - Tablet scans this QR code

---

## 🚀 Production Checklist

Before deploying to production:

- [ ] Update JWT secrets (use Azure Key Vault or similar)
- [ ] Set CORS origins to production domain
- [ ] Enable HTTPS
- [ ] Configure real SMS provider (Twilio, AWS SNS, etc.)
- [ ] Set up logging infrastructure (Serilog, ELK, Application Insights)
- [ ] Configure backup strategy for SQL Server
- [ ] Set up monitoring & alerting
- [ ] Run security audit
- [ ] Performance test with expected load
- [ ] Create deployment pipeline (GitHub Actions, Azure DevOps)

---

## 📞 Support

**Questions?** Check these first:
1. `ARCHITECTURE_SUMMARY.md` - Complete architecture overview
2. `IMPLEMENTATION_CHECKLIST.md` - What's implemented
3. Swagger UI at `/swagger` - Interactive API docs
4. Code comments - Inline documentation

---

**Happy coding!** 🎉
