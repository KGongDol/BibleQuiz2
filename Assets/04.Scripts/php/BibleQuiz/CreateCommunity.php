<?php

    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $mark = $_POST['Input_Mark'];
    $commuName = $_POST['Input_CommuName'];
    $commuType = $_POST['Input_CommuType'];
    $conditionType = $_POST['Input_ConditionType'];
    $introduce = $_POST['Input_Introduce'];
    $price = $_POST['Input_Price'];
    if($price == null)
        $price = 200;
    // 중복되는 이름 있는지 조사
    $sql ="SELECT * FROM BG_Church WHERE commu_name = '$commuName' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    if($count > 0)
    {
        echo "OverlapName";
        exit();
        mysqli_close($con);
    }

    // 등록하기
    $sql = "INSERT INTO BG_Church SET commu_name ='$commuName',
                                        commu_type ='$commuType',
                                        commu_introduce = '$introduce',
                                        commu_maxmember = 50,
                                        commu_curmember = 1,
                                        commu_leaderno = '$userNo',
                                        commu_level = 1,
                                        commu_exp = 0,
                                        commu_score = 0,
                                        commu_conditiontype = '$conditionType',
                                        commu_mark = '$mark' ";
    $createResult =mysqli_query($con,$sql);
    if($createResult != null)
    {
        // 유저 비용 지불
        $sql = "SELECT * FROM BG_User WHERE no ='$userNo' ";
        $result= mysqli_query($con,$sql);
        $row = mysqli_fetch_assoc($result);
        $userHeart = $row['heart'];

        if($userHeart < $price)
        {
            exit();
            mysqli_close($con);
        }
        else
        {
            // 새로 만든 공동체 번호 알아오기
            $sql = "SELECT * FROM BG_Church WHERE commu_name ='$commuName' ";
            $result= mysqli_query($con, $sql);
            $row = mysqli_fetch_assoc($result);
            $commuNo = $row['commu_no'];

            // 유저 공동체 바꾸기
            $sql = "UPDATE BG_User SET heart = heart-'$price', church = '$commuNo'  WHERE no ='$userNo' ";
            mysqli_query($con, $sql);

            echo "Success";
        }
    }

    mysqli_close($con);
?>c