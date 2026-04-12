<?php
    include("../dbconn.php");

    $id          = mysqli_real_escape_string($con, trim($_POST['Input_Id']));
    $accountType = (int)$_POST['Input_AcType'];
    $nick        = mysqli_real_escape_string($con, trim($_POST['Input_NickName']));
    $email       = mysqli_real_escape_string($con, trim($_POST['Input_Email']));

    // 닉네임 중복 체크
    $result = mysqli_query($con, "SELECT no FROM BG_User WHERE nickname = '$nick' LIMIT 1");
    if (mysqli_num_rows($result) > 0)
    {
        mysqli_close($con);
        echo "Override";
        exit();
    }

    if ($nick == null || $nick == "")
    {
        mysqli_close($con);
        echo "Nick is empty";
        exit();
    }

    // 계정 등록
    $sql    = "INSERT INTO BG_User SET id = '$id', nickname = '$nick', accountType = '$accountType', Email = '$email'";
    $result = mysqli_query($con, $sql);

    // 등록된 유저 no 조회
    $row     = mysqli_fetch_assoc(mysqli_query($con, "SELECT no, nickname FROM BG_User WHERE id = '$id' LIMIT 1"));
    $ownerid = (int)$row['no'];

    // 닉네임이 비어있으면 업데이트
    if (empty($row['nickname']))
    {
        mysqli_query($con, "UPDATE BG_User SET nickname = '$nick' WHERE id = '$id' LIMIT 1");
    }

    if ($result)
    {
        // 기본 아이템 일괄 등록
        $defaultItems = [
            [1, 1], [2, 1], [3, 1], [4, 1],  // 남학생 의상 (착용)
            [5, 0], [6, 1], [7, 1], [8, 0],  // 여학생 의상
            [9, 1], [11, 1],                  // 기본 표정
        ];
        foreach ($defaultItems as $item)
        {
            mysqli_query($con, "INSERT INTO BG_UserItem SET useritem_itemid = '{$item[0]}',
                                                            useritem_ownerid = '$ownerid',
                                                            useritem_equip   = '{$item[1]}'");
        }

        // 기본 교실 테마 등록
        mysqli_query($con, "INSERT INTO BG_UserTheme SET usertheme_themeid = 1,
                                                         usertheme_ownerid = '$ownerid',
                                                         usertheme_level   = 1,
                                                         usertheme_equip   = 1");

        $JSON['data'] = $ownerid;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
        echo "Regist Account Successfully";
    }

    mysqli_close($con);
?>
