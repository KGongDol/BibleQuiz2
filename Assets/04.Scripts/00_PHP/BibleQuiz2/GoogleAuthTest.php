<?php
    include("../dbconn.php");

    // 서버로 전달된 토큰
    $idToken = isset($_POST['id_token']) ? trim($_POST['id_token']) : '';

    if (empty($idToken)) {
        echo "Token is Invalid";
        exit;
    }

    // 구글 콘솔에서 발급받은 클라이언트 ID
    $clientId = '1004291582967-a3un1hgr8lvr642mm8o8gaia02ig5979.apps.googleusercontent.com';

    // 구글의 토큰 검증 URL
    $url = "https://oauth2.googleapis.com/tokeninfo?id_token=" . urlencode($idToken);

    // cURL을 사용하여 토큰 검증 요청 보내기
    $ch = curl_init();
    curl_setopt($ch, CURLOPT_URL, $url);
    curl_setopt($ch, CURLOPT_RETURNTRANSFER, 1);
    curl_setopt($ch, CURLOPT_TIMEOUT, 10);
    curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, true);
    $response = curl_exec($ch);
    curl_close($ch);

    if (empty($response)) {
        echo "Token is Invalid";
        mysqli_close($con);
        exit;
    }

    $decodedResponse = json_decode($response, true);

    if (isset($decodedResponse['aud']) && $decodedResponse['aud'] === $clientId)
    {
        echo "Token is Valid";
    }
    else
    {
        echo "Token is Invalid";
    }

    mysqli_close($con);
?>
