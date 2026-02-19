import { http } from "./client";
import type { AnswerResultDto, QuizMode, QuizQuestionDto, SubmitAnswerDto } from "../types/dtos";

export async function getNextQuestion(userId: string, mode: QuizMode): Promise<QuizQuestionDto> {
  return await http<QuizQuestionDto>(`/api/quiz/next?userId=${encodeURIComponent(userId)}&mode=${mode}`);
}

export async function submitAnswer(dto: SubmitAnswerDto): Promise<AnswerResultDto> {
  return await http<AnswerResultDto>(`/api/quiz/answer`, {
    method: "POST",
    body: JSON.stringify(dto),
  });
}
