<?php

    include("../dbconn.php");

    $id   = trim($_POST['Input_RegID']);
    $pw   = trim($_POST['Input_RegPW']);
    $nick = trim($_POST['Input_RegNick']);

    preg_replace('/[^ㄱ-ㅎㅏ-ㅣ]/', '', $nick);

    $sql = "SELECT * FROM BG_User WHERE nickname = '$nick' ";
    $result =mysqli_query($con,$sql);
    $count = mysqli_num_rows($result);
    if($count > 0)
    {
        exit();
        mysqli_close();
        echo "Override";
    }

    $sql = "SELECT PASSWORD('$pw') AS pass";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $pw = $row['pass'];

    $sql = "INSERT INTO BG_User SET id = '$id', 
                                    pw = '$pw', 
                                    nickname = '$nick' ";
    
    $result = mysqli_query($con, $sql);
    
    $sql = "SELECT no FROM BG_User WHERE id = '$id' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $ownerid = $row['no'];

    if($result)
    {
        // 기본 남학생 의상 추가 (착용)
        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '1',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '1' ";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '2',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '1'";
        mysqli_query($con, $sql);
        
        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '3',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '1'";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '4',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '1'";
        mysqli_query($con, $sql);

        // 기본 여학생 의상 추가 (미착용)
        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '5',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0'";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '6',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0'";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '7',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0'";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '8',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0'";
        mysqli_query($con, $sql);
        
        // 기본 교실 테마 추가
        $sql = "INSERT INTO BG_UserTheme SET usertheme_themeid =1,
                                             usertheme_ownerid = '$ownerid',
                                             usertheme_level = 1,
                                             usertheme_equip = 1";
        mysqli_query($con, $sql);
        
        // 기본 표정 추가
        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '9',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '1' ";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '10',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0' ";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '11',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '1' ";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '12',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0' ";
        mysqli_query($con, $sql);

        $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '13',
                                            useritem_ownerid = '$ownerid',
                                            useritem_equip = '0' ";
        mysqli_query($con, $sql);

        echo "Regist Account Successfully";
    }

    mysqli_close($con);
?>