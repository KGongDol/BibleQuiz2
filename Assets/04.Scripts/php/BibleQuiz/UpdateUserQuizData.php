<?php
    include("../dbconn.php");

    $id = $_POST['Input_id'];
    $nick = $_POST['Input_nick'];
    $quizNo = $_POST['Input_quizNo'];
    $isCorrect = $_POST['Input_isCorrect'];
    $section = $_POST['Input_section'];

    // $quizNo =8;
    // $isCorrect = 10;
    // $id = 'wjst';
    // $nick = '상현이';
    // $section ='Genesis';


    $section = '$.'.$section;
    // 해당 유저의 quizData에서 section으로 된 키에서 모든 배열중 quizNo와 일치하는 첫번째값을 찾기.
    $sql = "SELECT json_extract(quizData, '$section') as mine FROM BG_User WHERE id = '$id' and nickname = '$nick' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $array = json_decode($row['mine']);
    $count = count($array);
    $index = -1;

    
    for($i =0; $i < $count; $i++)
    {
        if($array[$i][0] == $quizNo)
        {
            $index = $i;
        }
    }

    // index 가 -1일 경우... 처음 만나는 문제, 아닐 경우 이미 풀었던 문제
    if($index == -1)
    {
        $sql = "UPDATE BG_User SET quizData = json_array_append(quizData,'$section', JSON_ARRAY('$quizNo','$isCorrect')) WHERE id = '$id'";
        $result = mysqli_query($con, $sql);

        echo "Success";
    }
    else
    {
        $section = $section.'['.$index.']';
        $sql = "UPDATE BG_User SET quizData = json_replace(quizData, '$section', JSON_ARRAY('$quizNo', '$isCorrect')) where id = '$id'";
        $result = mysqli_query($con, $sql);

        echo "Success";
    }

    // 있다면 해당 배열의 인덱스를 알아내고 값 변경하기
    // 없다면 그냥 데이터 넣기

    mysqli_close($con);
?>