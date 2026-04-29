<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>도전성경골든벨 계정삭제</title>
    <style>
        @font-face { font-family: 'HakgyoansimWoojuR'; src: url('https://fastly.jsdelivr.net/gh/projectnoonnu/noonfonts_2307-2@1.0/HakgyoansimWoojuR.woff2') format('woff2'); font-weight: normal; font-style: normal; }
        html {
            font-size :  62.5%;
            height : 100%;
        }
        .InputContainer
        {
            background-color: rgb(44, 44, 44);
            padding:1%;
            text-align:center;
        }

        .inputName
        {
            font-family: 'HakgyoansimWoojuR';
            color:rgb(44, 44, 44);
            background-color: #fff;
            font-size:1.5rem;
            border: none;
            border-radius: 7px;
            width:100px;
            height:30px;
            text-align:center;
            padding:0 1%;

            margin:0 auto;
        }

        .submitButton
        {
            font-family: 'HakgyoansimWoojuR';
            font-size:1.5rem;
            width:40px;
            height:40px;
            border:none;
            border-radius: 7px;
            height:30px;
            margin:0 2%;
        }
    </style>
</head>
<body>
    <div class="Title">
        <h1 style="text-align:center">도전성경골든벨 계정삭제하기</h1>
    <div>

    <div class="Guide">
        <h2 style="text-align:center; font-size:1.2em;">
            * 계정을 삭제할 경우 서버에 저장된 모든 데이터(아이템, 구매내역 등)도 함께 삭제됩니다.
        </h2>

        <h2 style="text-align:center; font-size:1.2em;">
            * 실수를 방지하거나 변심을 고려하여 계정삭제를 요청한 날짜를 기준으로 14일 후에 데이터가 소멸됩니다. (이 기간 내에는 언제든지 계정삭제 요청을 취소할 수 있습니다.)
        </h2>

        <h2 style="text-align:center; font-size:1.2em;">
            * 계정과 데이터가 삭제된 이후에는 복구가 어려우니 신중하게 결정해주세요!
        </h2>
    </div>
    <div class= "InputContainer">

    <form method="post" action="./DeleteAccount.php">
        <h2 style="text-align:center; color:#fff; font-size:1.2em;">계정을 삭제하기 원하시면 아래 입력창에 "계정삭제동의"를 입력해주세요.</h2>
        <input class="inputName" type="inputfield"  maxlength="7" name = "name" placeholder="여기에 입력" ></input>
        <button type="submit" class="submitButton">확인</button>
    </div>
</body>
</html>