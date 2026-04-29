<?php
/**
 * AppleAuthTest.php
 * Apple Sign-In Identity Token 검증 엔드포인트
 *
 * [요청]  POST  identity_token : Apple에서 받은 JWT Identity Token
 *
 * [응답]
 *   {"result":"Token is Valid",   "apple_user_id":"..."}
 *   {"result":"Token is Invalid", "reason":"..."}
 *   {"result":"Error",            "reason":"..."}
 *
 * [주의] $bundle_id 를 실제 iOS 앱 Bundle ID로 변경 필요
 */

header('Content-Type: application/json; charset=utf-8');
require_once('../dbconn.php'); // $con (mysqli) 로드

// ── iOS 앱 Bundle ID ────────────────────────────────────────────────
$bundle_id = 'com.Soonta.BibleQuizChallenge'; // ← 실제 Bundle ID로 변경 필요
// ────────────────────────────────────────────────────────────────────

$identity_token = isset($_POST['identity_token']) ? trim($_POST['identity_token']) : '';

if (empty($identity_token)) {
    echo json_encode(['result' => 'Error', 'reason' => 'identity_token is missing']);
    exit;
}

// ── 1. JWT 파싱 ──────────────────────────────────────────────────────
$parts = explode('.', $identity_token);
if (count($parts) !== 3) {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'Malformed JWT']);
    exit;
}

$header  = json_decode(base64url_decode($parts[0]), true);
$payload = json_decode(base64url_decode($parts[1]), true);

if (!isset($header['kid'])) {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'No kid in header']);
    exit;
}

// ── 2. Apple 공개키 취득 (파일 캐시 1시간) ───────────────────────────
$jwks = get_apple_jwks();
if ($jwks === null) {
    echo json_encode(['result' => 'Error', 'reason' => 'Failed to fetch Apple public keys']);
    exit;
}

$matching_key = null;
foreach ($jwks['keys'] as $key) {
    if ($key['kid'] === $header['kid']) {
        $matching_key = $key;
        break;
    }
}
if ($matching_key === null) {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'No matching public key']);
    exit;
}

// ── 3. 서명 검증 ─────────────────────────────────────────────────────
$pem = jwk_to_pem($matching_key);
if ($pem === false) {
    echo json_encode(['result' => 'Error', 'reason' => 'Failed to convert JWK to PEM']);
    exit;
}

$verified = openssl_verify(
    $parts[0] . '.' . $parts[1],
    base64url_decode($parts[2]),
    openssl_pkey_get_public($pem),
    OPENSSL_ALGO_SHA256
);
if ($verified !== 1) {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'Signature verification failed']);
    exit;
}

// ── 4. 클레임 검증 ───────────────────────────────────────────────────
if (($payload['iss'] ?? '') !== 'https://appleid.apple.com') {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'Invalid issuer']);
    exit;
}
if (($payload['aud'] ?? '') !== $bundle_id) {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'Invalid audience']);
    exit;
}
if (($payload['exp'] ?? 0) < time()) {
    echo json_encode(['result' => 'Token is Invalid', 'reason' => 'Token expired']);
    exit;
}

// ── 5. 검증 성공 ─────────────────────────────────────────────────────
$apple_user_id = $payload['sub'] ?? '';
$email         = $payload['email'] ?? '';

mysqli_close($con);

echo json_encode([
    'result'        => 'Token is Valid',
    'apple_user_id' => $apple_user_id,
    'email'         => $email,
]);
exit;


// ════════════════════════════════════════════════════════════════════
// 헬퍼 함수
// ════════════════════════════════════════════════════════════════════

function base64url_decode(string $data): string
{
    $padded = str_pad(
        strtr($data, '-_', '+/'),
        strlen($data) + (4 - strlen($data) % 4) % 4,
        '='
    );
    return base64_decode($padded);
}

function get_apple_jwks(): ?array
{
    $cache_file = sys_get_temp_dir() . '/apple_jwks_cache.json';
    $cache_ttl  = 3600;

    if (file_exists($cache_file) && (time() - filemtime($cache_file)) < $cache_ttl) {
        $cached = @file_get_contents($cache_file);
        if ($cached !== false) return json_decode($cached, true);
    }

    $ch = curl_init('https://appleid.apple.com/auth/keys');
    curl_setopt_array($ch, [
        CURLOPT_RETURNTRANSFER => true,
        CURLOPT_TIMEOUT        => 10,
        CURLOPT_SSL_VERIFYPEER => true,
    ]);
    $response = curl_exec($ch);
    curl_close($ch);

    if (empty($response)) return null;

    @file_put_contents($cache_file, $response);
    return json_decode($response, true);
}

function jwk_to_pem(array $jwk): string|false
{
    if (!isset($jwk['n'], $jwk['e'])) return false;

    $n = base64url_decode($jwk['n']);
    $e = base64url_decode($jwk['e']);

    if (ord($n[0]) & 0x80) $n = "\x00" . $n;
    if (ord($e[0]) & 0x80) $e = "\x00" . $e;

    $seq  = "\x02" . encode_length(strlen($n)) . $n
          . "\x02" . encode_length(strlen($e)) . $e;
    $seq  = "\x30" . encode_length(strlen($seq)) . $seq;

    $oid  = "\x30\x0d\x06\x09\x2a\x86\x48\x86\xf7\x0d\x01\x01\x01\x05\x00";
    $bits = "\x03" . encode_length(strlen($seq) + 1) . "\x00" . $seq;
    $der  = "\x30" . encode_length(strlen($oid . $bits)) . $oid . $bits;

    return "-----BEGIN PUBLIC KEY-----\n"
         . chunk_split(base64_encode($der), 64, "\n")
         . "-----END PUBLIC KEY-----\n";
}

function encode_length(int $len): string
{
    if ($len < 128) return chr($len);
    $b = '';
    for ($tmp = $len; $tmp > 0; $tmp >>= 8) $b = chr($tmp & 0xff) . $b;
    return chr(0x80 | strlen($b)) . $b;
}
