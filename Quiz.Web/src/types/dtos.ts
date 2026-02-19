export type QuizMode = "Binary" | "MultipleChoice";

export type QuizQuestionDto = {
  attemptId: string;
  quoteId: number;
  quoteText: string;
  mode: QuizMode | number; // if your API sends enum as number, we’ll normalize
  options: string[];
  proposedAuthorName?: string | null;
};

export type SubmitAnswerDto = {
  attemptId: string;
  answer: string;
};

export type AnswerResultDto = {
  isCorrect: boolean;
  message: string;
  correctAuthor: string;
};
