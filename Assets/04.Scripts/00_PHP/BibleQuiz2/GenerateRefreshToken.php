<?php
    if($_POST['code'] != null)
        $lawCode = $_POST['code'];
    else
        $lawCode = '4%2F0AeanS0avw831OKIQgh6H2me6g7hd7mq8FVI0Ql8HxmiURQribJZmOXENS7m9T9KyBgcR-A';

    $clidenId = '182871916248-8s1ei1lnd57ald8gh7atmhf0v9j6ohkq.apps.googleusercontent.com';
    $clientSecret = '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';

    //$clientId = base64_encode($clientId);
    $authCode = urldecode($lawCode);

    $data = array(
        'client_id'=>$clidenId,
        'client_secret'=>$clientSecret,
        'code'=>$authCode,
        'redirect_uri'=>"https://wjst4321.mycafe24.com/BibleQuiz/MyRedirect.php",
        'grant_type'=>'authorization_code'
    );

    // cURL을 사용하여 토큰 검증 요청 보내기
    $ch = curl_init('https://oauth2.googleapis.com/token');
    //curl_setopt($ch, CURLOPT_URL, $url);
    curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
    curl_setopt($ch, CURLOPT_POST, true);
    curl_setopt($ch, CURLOPT_POSTFIELDS, http_build_query($data));
    curl_setopt($ch, CURLOPT_HTTPHEADER, ['Content-Type: application/x-www-form-urlencoded']);
    $response = curl_exec($ch);
    $tokenData = json_decode($response, true);
    echo "Refresh Token: " . $tokenData['refresh_token'] . '<br>';
    // 결과 출력
    if (isset($tokenData['refresh_token'])) {
        echo "Refresh Token: " . $tokenData['refresh_token'] . '<br>';
    } else {
        echo "Error: " . $tokenData['error'].'<br>';
        echo "Error: " . $tokenData['error_description'].'<br>';
        echo 'Error: ' . curl_error($ch).'<br>';
        echo 'LawCode : '.$lawCode.'<br>';
        echo 'Decode :  '.$authCode;
    }

    // if (isset($tokenData)) {
    //     echo '<pre>'; // 출력 형식을 읽기 쉽게 설정
    //     print_r($tokenData); // 배열이나 객체의 구조를 출력
    //     echo '</pre>';
    // } else {
    //     echo '<br>No data found in $tokenData.';
    // }

    if(isset($tokenData['error']) == null)
    {
        echo "Success";
        $JSON['data'] = $tokenData;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
    }

    curl_close($ch);

?>