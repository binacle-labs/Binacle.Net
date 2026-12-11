# frozen_string_literal: true

module Binacle
  module Www
    # A section cut into columns. Part of the section converter, whose helpers it uses.
    module Columns
      COLUMNS = 'columns'

      private

      # The columns start at the first h3 and end at a rule, which is not drawn.
      def divide(blocks, looks)
        looks.include?(COLUMNS) ? part_columns(blocks) : [blocks, [], []]
      end

      def part_columns(blocks)
        first = blocks.index { |block| block.name == 'h3' }
        raise ArgumentError, "columns with no h3 in: #{blocks.first.text.strip}" unless first

        rest = blocks.drop(first)
        last = rest.index { |block| block.name == 'hr' } || rest.size
        [blocks.take(first), rest.take(last), rest.drop(last + 1)]
      end

      def draw_columns(blocks)
        columns = blocks.slice_before { |block| block.name == 'h3' }.map do |column|
          column.each { |block| name_in_column(block) }
          %(<div class="columns__column">\n#{join(column)}\n</div>)
        end
        %(<div class="columns">\n#{columns.join("\n")}\n</div>)
      end

      def name_in_column(block)
        add_class(block, 'columns__text') if block.name == 'p'
        add_class(block, 'labelled-list--small') if block.classes.include?('labelled-list')
      end
    end
  end
end
